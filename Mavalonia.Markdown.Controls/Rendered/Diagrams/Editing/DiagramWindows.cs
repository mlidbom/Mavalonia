using Avalonia.Controls;
using Avalonia.LogicalTree;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>The windows in which a person edits the diagrams of the document of a <see cref="MarkdownEditor"/>. What they accept in one goes in the document, as one step to undo.</summary>
sealed class DiagramWindows
{
   readonly MarkdownEditor _editor;
   readonly RenderedEditorView _view;

   ///<summary>Usually one at most, as a dialog keeps the person from opening another. An application may show them otherwise: see <see cref="MarkdownEditor.ShowDiagramWindow"/>.</summary>
   readonly List<(EditedDiagram Diagram, DiagramWindow Window)> _open = [];

   internal UndecidedDiagrams UndecidedDiagrams { get; } = new();

   ///<param name="editor">The editor.</param>
   ///<param name="view">The view of it that shows the diagrams.</param>
   internal DiagramWindows(MarkdownEditor editor, RenderedEditorView view)
   {
      _editor = editor;
      _view = view;
      _view.ActualThemeVariantChanged += (_, _) => FollowTheTheme();
      _view.AttachedToLogicalTree += (_, _) => FollowTheTheme();
   }

   ///<summary>The way that the application says, or else as a dialog of the window that the editor is in. Null when there's neither.</summary>
   Func<Window, Task>? WayToShowOne => _editor.ShowDiagramWindow ?? (TopLevel.GetTopLevel(_editor) is Window ? ShowAsADialog : null);

   DiagramEditor? CreateDiagramEditor(TopLevel window) => _editor.HasDiagramEditor ? _editor.CreateDiagramEditor(window) : null;

   Task ShowAsADialog(Window window)
   {
      window.ShowInTaskbar = false;
      return window.ShowDialog((Window)TopLevel.GetTopLevel(_editor)!);
   }

   ///<summary>Whether one can be shown, and the editor is in a window itself.</summary>
   internal bool CanOpenOne => WayToShowOne is not null && _view.Editor is not null;

   ///<summary>Has the view show a link to edit a diagram, or none where no window can be shown. To be done when that may have changed.</summary>
   internal void ShowWhetherOneCanBeOpened() => _view.EditDiagram = WayToShowOne is null ? null : block => OpenFor(FindUnfinished(block) ?? new ExistingDiagram(Guid.NewGuid(), _editor.Document, block));

   ///<inheritdoc cref="MarkdownEditor.InsertDiagram"/>
   internal void OpenForANewOne(string example) => OpenFor(new NewDiagram(Guid.NewGuid(), _editor.Document, _editor.Selection.End, example));

   ///<inheritdoc cref="MarkdownEditor.EditDiagram"/>
   internal bool TryOpen(DiagramDraft draft)
   {
      if(!CanOpenOne || FindDiagramOf(draft) is not {} diagram) return false;

      OpenFor(diagram, draft.Source);
      return true;
   }

   ///<summary>The diagrams that the person edits in a window now, or has changed in one that somebody else has closed.</summary>
   IEnumerable<EditedDiagram> Unfinished => [.._open.Select(it => it.Diagram), ..UndecidedDiagrams.All];

   ///<param name="block">A diagram, as it's rendered now.</param>
   EditedDiagram? FindUnfinished(CodeBlock block) => Unfinished.FirstOrDefault(it => it.FindIn(_view.Editor!)?.Source == block.Source);

   ///<summary>Null when the document doesn't have it.</summary>
   EditedDiagram? FindDiagramOf(DiagramDraft draft)
   {
      if(Unfinished.FirstOrDefault(it => it.Id == draft.Id && !it.IsGoneFrom(_view.Editor!)) is {} unfinished) return unfinished;
      if(draft.OriginalSource is null) return new NewDiagram(draft.Id, _editor.Document, draft.Position ?? _editor.Document.TextLength, code: "");

      return ExistingDiagram.Find(_view.Editor!, draft.Position, draft.OriginalSource) is {} block ? FindUnfinished(block) ?? new ExistingDiagram(draft.Id, _editor.Document, block) : null;
   }

   ///<summary>
   /// Has the person edit <paramref name="diagram"/> in a window. The one that they edit it in already, if there is one, comes to the front instead.<br/>
   /// They go on with <paramref name="draft"/>, or, when that's null, with what they had changed it into when a window for it was last closed by somebody else.
   ///</summary>
   void OpenFor(EditedDiagram diagram, string? draft = null)
   {
      if(_open.Find(it => it.Diagram == diagram).Window is {} already) already.ComeToTheFront();
      else Open(diagram, draft ?? UndecidedDiagrams.FindSourceOf(diagram)).SurfaceExceptions();
   }

   async Task Open(EditedDiagram diagram, string? draft)
   {
      var window = WindowFor(diagram);
      window.DraftChanged += source => UndecidedDiagrams.Set(diagram, source);
      if(draft is not null) window.GoOnWith(draft);
      _open.Add((diagram, window));
      try
      {
         await WayToShowOne!(window);
      }
      finally
      {
         _open.Remove((diagram, window)); // Also when the application fails to show it, so that the person can try again.
      }

      _editor.FocusTheView();
   }

   DiagramWindow WindowFor(EditedDiagram diagram)
   {
      var windowOfTheEditor = TopLevel.GetTopLevel(_view)!;
      var window = new DiagramWindow
      {
         OriginalSource = diagram.Code,
         IsNew = diagram.IsNew,
         GetAppearance = () => Appearance,
         CreateDiagramEditor = CreateDiagramEditor,
         Write = (source, evenIfChangedMeanwhile) => _editor.Write(diagram, source, evenIfChangedMeanwhile),
         Icon = (windowOfTheEditor as Window)?.Icon,
         RequestedThemeVariant = _view.ActualThemeVariant
      };
      window.FitOnTheScreenOf(windowOfTheEditor);
      return window;
   }

   ///<summary>Whether the view is in a window, whose theme gives it its looks. It's in none while the tab of an IDE that it's in is hidden, and a person may go on editing a diagram then.</summary>
   ///<remarks>As it's taken out of one, it has no variant of the theme first, and is still in the tree then. As it's put in one, it has the variant first, and none of the theme's resources before it's in the tree.</remarks>
   // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract : Avalonia doesn't say that it can be null.
   bool HasATheme => ((ILogical)_view).IsAttachedToLogicalTree && _view.ActualThemeVariant is not null;

   ///<summary>The looks that the diagrams have in the view, or had when it last had a theme.</summary>
   MarkdownAppearance Appearance => HasATheme || field is null ? field = _view.Appearance : field;

   void FollowTheTheme()
   {
      if(!HasATheme) return;

      foreach(var (_, window) in _open) window.RequestedThemeVariant = _view.ActualThemeVariant;
   }
}
