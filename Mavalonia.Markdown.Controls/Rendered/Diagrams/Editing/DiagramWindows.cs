using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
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

   ///<param name="editor">The editor.</param>
   ///<param name="view">The view of it that shows the diagrams.</param>
   internal DiagramWindows(MarkdownEditor editor, RenderedEditorView view)
   {
      _editor = editor;
      _view = view;
   }

   ///<summary>Has the person edit <paramref name="block"/>, a diagram as it's rendered now, in a window that <paramref name="show"/> shows, which ends once that is closed. The one that they edit it in already, if there is one, comes to the front instead.</summary>
   internal async Task Open(CodeBlock block, Func<Window, Task> show)
   {
      if(_open.Find(it => it.Diagram.IsAt(block)).Window is {} already)
      {
         already.Activate();
         return;
      }

      var diagram = new EditedDiagram(_editor.Document, block);
      var window = WindowFor(diagram);
      _open.Add((diagram, window));
      using(window.Bind(ThemeVariantScope.RequestedThemeVariantProperty, _view.GetObservable(ThemeVariantScope.ActualThemeVariantProperty))) await show(window);
      _open.Remove((diagram, window));
      _view.Focus();
   }

   DiagramWindow WindowFor(EditedDiagram diagram) => new()
   {
      OriginalSource = diagram.Code,
      GetAppearance = () => _view.Appearance,
      Replace = (source, evenIfChangedMeanwhile) => _editor.Replace(diagram, source, evenIfChangedMeanwhile),
      Icon = (TopLevel.GetTopLevel(_view) as Window)?.Icon
   };
}
