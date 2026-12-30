using System.Collections.Immutable;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Controls.Formatting;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.CodeButtons;
using Mavalonia.Markdown.Controls.Rendered.Diagrams;
using Mavalonia.Markdown.Controls.Rendered.Input;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Controls.Rendered.Tables;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Shows a markdown document as it is rendered, and lets a person edit it there.</summary>
public partial class RenderedEditorView : RenderedMarkdownView, IHasFormattingKeys, IHasTableGestures
{
   readonly BlinkingCaret _blinkingCaret;
   readonly KeyboardInput _keyboard;
   readonly InputMethodClient _inputMethod;
   readonly TableHandlesView _tableHandles;
   readonly PointedCodeButtons _codeButtons;
   readonly FoundInTheBlocks<SourceHighlight, IBrush> _highlightsInTheBlocks = new(it => (it.Background, it.Range), (rendered, range) => rendered.PartsToHighlight(range));
   readonly FoundInTheBlocks<SourceLink, LinkOfTheApplication> _linksInTheBlocks = new(it => (LinkOfTheApplication.Of(it), it.Range), (rendered, range) => rendered.PartsToLink(range));

   readonly FoundInTheBlocks<SourceRange, SourceRange> _misspelledWordsInTheBlocks = new(it => (it, it), (rendered, range) => rendered.PartsShowing(range));

   ///<summary>Null while no document is shown.</summary>
   DiagramsBelowTheirCode? _diagrams;

   ///<summary>What the diagrams in it were last looked for in. Null until they are.</summary>
   RenderedMarkdown? _latestWithDiagrams;

   ///<summary>What the links that the application draws were last looked for in. Null until they are.</summary>
   RenderedMarkdown? _latestWithDrawnLinks;

   ///<summary>Null until the watermark is drawn, and again once the view is detached from the visual tree.</summary>
   LaidOutWatermark? _watermark;

   static RenderedEditorView()
   {
      AffectsRender<RenderedEditorView>(WatermarkProperty);
      TextInputMethodClientRequestedEvent.AddClassHandler<RenderedEditorView>((view, request) => request.Client = view._inputMethod);
   }

   [PublicAPI]
   public RenderedEditorView()
   {
      _blinkingCaret = new BlinkingCaret(InvalidateVisual);
      ClipboardInput = new ClipboardInput(this);
      _keyboard = new KeyboardInput(this);
      _inputMethod = new InputMethodClient(this);
      _tableHandles = new TableHandlesView(this);
      LogicalChildren.Add(_tableHandles);
      VisualChildren.Add(_tableHandles);
      _codeButtons = new PointedCodeButtons(Open, (diff, layout) => Editor!.ShowDiff(diff, isSideBySide: layout == DiffLayout.SideBySide));
      LogicalChildren.Add(_codeButtons);
      VisualChildren.Add(_codeButtons);
   }

   ///<summary>Edits the document that is shown. Null while none is.</summary>
   [PublicAPI]
   public RenderedEditor? Editor
   {
      get;
      set
      {
         if(field is not null) field.Changed -= ShowTheChange;
         field = value;
         _diagrams = value is null ? null : new DiagramsBelowTheirCode(value.Document);
         if(field is not null) field.Changed += ShowTheChange;
         field?.ShowImages(SourcesOfLoadedImages);
         ShowTheLinksThatAreDrawn();
         ShowTheDiagramsThatAreDrawn();
         ApplyDiffLayout();
         InvalidateWhatIsShown();
      }
   }

   ///<summary>The descriptions in the document that a diagram has been drawn of. They stay some while it's drawn anew, such as in the colours of another theme.</summary>
   internal ImmutableHashSet<string> DrawableDescriptions { get; private set; } = [];

   ///<summary>To be done when something else is rendered, or when there may be other diagrams than before. While the view is in no window, it doesn't have the looks yet that they're to be drawn with.</summary>
   void ShowTheDiagramsThatAreDrawn()
   {
      if(Editor is not {} editor || !this.IsAttachedToVisualTree()) return;

      _latestWithDiagrams = editor.Rendered;
      DrawableDescriptions = [..editor.Rendered.Blocks.OfType<CodeBlock>().Where(it => it.DescribesDiagram && IsDrawable(it)).Select(it => it.Text.Value)];
      editor.ShowDiagrams(DrawableDescriptions);

      bool IsDrawable(CodeBlock code) => DrawableDescriptions.Contains(code.Text.Value) || Appearance.DiagramOf(code) is { IsDrawn: true };
   }

   private protected override void ApplyDiffLayout() => Editor?.ShowDiffs(DiffLayout == DiffLayout.SideBySide);

   ///<summary>The <see cref="Link.Target"/> of each link in the document that the application draws.</summary>
   internal ImmutableHashSet<string> DrawnLinks { get; private set; } = [];

   ///<summary>To be done when something else is rendered, or when the application may draw other links than before.</summary>
   void ShowTheLinksThatAreDrawn()
   {
      if(Editor is not {} editor) return;

      _latestWithDrawnLinks = editor.Rendered;
      DrawnLinks = FindDrawnLinks(editor.Rendered);
      editor.ShowDrawnLinks(DrawnLinks);
   }

   private protected override void ShowOtherDrawnLinks()
   {
      ShowTheLinksThatAreDrawn();
      base.ShowOtherDrawnLinks();
   }

   private protected override void ShowOtherDiagrams()
   {
      ShowTheDiagramsThatAreDrawn();
      base.ShowOtherDiagrams();
   }

   internal override SelectableMarkdown? Shown => Editor;

   internal IClipboardInput ClipboardInput { get; }

   ///<summary>What is highlighted, the uppermost last: the <see cref="MarkdownEditor.Highlights"/>, and then the <see cref="MarkdownEditor.HighlightedMatches"/>.</summary>
   internal IReadOnlyList<SourceHighlight> Highlights
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
         UpdateDiffViews();
      }
   } = [];

   private protected override PartsByBlock<IBrush> HighlightsToDraw => Editor is {} editor ? _highlightsInTheBlocks.Of(Highlights, editor.Rendered) : PartsByBlock<IBrush>.None;

   ///<summary>What the application shows as links, the uppermost last: see <see cref="MarkdownEditor.Links"/>.</summary>
   internal IReadOnlyList<SourceLink> Links
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
         UpdateDiffViews();
      }
   } = [];

   ///<summary>What is marked as misspelled: see <see cref="MarkdownEditor.MisspelledWords"/>.</summary>
   internal IReadOnlyList<SourceRange> MisspelledWords
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
      }
   } = [];

   private protected override PartsByBlock<SourceRange> MisspelledWordsToMark => Editor is {} editor ? _misspelledWordsInTheBlocks.Of(MisspelledWords, editor.Rendered) : PartsByBlock<SourceRange>.None;

   private protected override void Open(CodeBlock shown) => OpenInWindow(shown is VisualizedCodeBlock visualization ? visualization.Code : shown, GetLinksIn(shown));

   ///<summary>Those of <see cref="Links"/> that are over <paramref name="shown"/>, one of the blocks that are rendered, in the text of that alone.</summary>
   IReadOnlyList<TextLink> GetLinksIn(CodeBlock shown) => [..LinksOfTheApplication.In(shown).Select(it => it.Item.PlaceOver(it.Part.RangeInBlock))];

   ///<summary>A click alone puts the caret in the text of a link.</summary>
   internal override bool FollowsLinksOnClick => false;

   private protected override PartsByBlock<LinkOfTheApplication> LinksOfTheApplication => Editor is {} editor ? _linksInTheBlocks.Of(Links, editor.Rendered) : PartsByBlock<LinkOfTheApplication>.None;

   ///<summary>Has a person edit a diagram in a window of its own. Null when none can be shown.</summary>
   internal Action<CodeBlock>? EditDiagram
   {
      get;
      set
      {
         var couldEditDiagrams = CanEditDiagrams;
         field = value;
         if(CanEditDiagrams != couldEditDiagrams) LayOutAnew(); // The captions of diagrams have a link to it, or don't.
      }
   }

   private protected override bool CanEditDiagrams => EditDiagram is not null;

   ///<summary>A button over a diagram would hide some of it, and the caption has the link to edit it already.</summary>
   private protected override bool CanOpenDiagramsFromCaptions => CanOpenCode;

   private protected override void RequestToEdit(CodeBlock diagram) => EditDiagram!(diagram);

   ///<summary>What the block, which is shown as it's edited, stands for.</summary>
   private protected override IReadOnlyList<RenderedBlock> ShownBelow(RenderedBlock block) => block switch
   {
      CodeInclusionLine line when CodeOf(line.Inclusion) is {} included => [new IncludedCodeBlock(line, included)],
      DiagramBlock diagram => _diagrams!.Below(diagram),
      CodeBlock { DescribesDiagram: true } code => _diagrams!.Below(code, Appearance.DiagramOf(code)),
      _ => []
   };

   ///<summary>An image is shown where its markup was once it's loaded, and that where the image was when images are to be loaded otherwise.</summary>
   private protected override void ShowOtherImages()
   {
      Editor?.ShowImages(SourcesOfLoadedImages);
      base.ShowOtherImages();
   }

   private protected override IEnumerable<InlineImage> ImagesShownAsMarkupToLoad => Editor!.ImagesToLoad;

   void ShowTheChange(object? sender, EventArgs e)
   {
      if(Editor!.Rendered != _latestWithDrawnLinks) ShowTheLinksThatAreDrawn();
      if(Editor.Rendered != _latestWithDiagrams) ShowTheDiagramsThatAreDrawn();
      InvalidateWhatIsShown();
      if(IsFocused) _blinkingCaret.Show();
      _inputMethod.CaretHasMoved();
   }

   private protected override void DrawOver(DrawingContext context)
   {
      if(Watermark is not null && Editor!.Document.TextLength == 0) DrawTheWatermark(context, Watermark);
      if(IsFocused && _blinkingCaret.IsSeen) context.FillRectangle(Appearance.Foreground, CaretRectangle);
   }

   void DrawTheWatermark(DrawingContext context, string watermark)
   {
      _watermark = LaidOutWatermark.Of(watermark, new Typeface(FontFamily), FontSize, Appearance.FaintForeground, _watermark);
      _watermark.Draw(context, Layout.StartOfTheFirstLine);
   }

   protected override void OnGotFocus(FocusChangedEventArgs e)
   {
      base.OnGotFocus(e);
      if(IsFromDiffView(e)) return;

      _blinkingCaret.Show();
      InvalidateVisual();
   }

   protected override void OnLostFocus(FocusChangedEventArgs e)
   {
      base.OnLostFocus(e);
      _blinkingCaret.Hide();
      InvalidateVisual();
   }

   protected override AutomationPeer OnCreateAutomationPeer() => new RenderedEditorAutomationPeer(this);

   ///<summary>The box of a task is a button. A link is text to put the caret in, unless the keys are pressed that links are followed with in any editor. A diagram isn't text, nor is a link in its caption.</summary>
   private protected override void ShowWhatIsAt(Point point, KeyModifiers modifiers, DocumentLayout layout)
   {
      base.ShowWhatIsAt(point, modifiers, layout);
      _tableHandles.PointAt(layout, point);
      _codeButtons.PointAt(ShownCaption is null ? layout.CodeAt(point) : null, CanOpenCode, Appearance.BackgroundOfButtons);

      var canBeClicked = TargetIn(layout, point, modifiers) is not null ? CanFollowLinks(modifiers) : CaptionLinkAt(point) is not null || DiagramToOpenAt(point, layout) is not null;
      if(layout.TaskWhoseBoxIsAt(point) is not null) Cursor = Cursors.OfAButton;
      else Cursor = canBeClicked ? Cursors.OfALink : Cursors.OfText;
   }

   internal override void PointAt(Point point, KeyModifiers modifiers)
   {
      _codeButtons.EndHiding();
      base.PointAt(point, modifiers);
   }

   private protected override void PointAtNothing()
   {
      base.PointAtNothing();
      _tableHandles.PointAtNothing();
      _codeButtons.PointAtNothing();
   }

   protected override void OnPointerPressed(PointerPressedEventArgs e)
   {
      _tableHandles.HideTip();
      base.OnPointerPressed(e);
   }

   protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
   {
      _tableHandles.HideTip();
      base.OnPointerWheelChanged(e);
   }

   protected override Size MeasureOverride(Size availableSize)
   {
      _tableHandles.Measure(availableSize);
      _codeButtons.Measure(Size.Infinity);
      return base.MeasureOverride(availableSize);
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      _tableHandles.Arrange(new Rect(finalSize));
      var arranged = base.ArrangeOverride(finalSize);
      _tableHandles.FollowLayout(LayOutAt(finalSize.Width));
      _codeButtons.Arrange(new Rect(finalSize).Deflate(new Thickness(0, 0, Padding.Right, 0)));
      return arranged;
   }

   protected override void OnTextInput(TextInputEventArgs e)
   {
      if(IsFromDiffView(e)) return;

      _tableHandles.HideTip();
      _codeButtons.HideUntilPointerMoves();
      _keyboard.Type(e);
   }

   protected override void OnKeyDown(KeyEventArgs e)
   {
      if(IsFromDiffView(e)) return;

      _tableHandles.HideTip();
      if(e.Key == Key.Escape && _tableHandles.IsDragging)
      {
         e.Handled = true;
         _tableHandles.CancelDrag();
      }
      else PressKey(e);
   }

   ///<summary>One that changes the text, such as Backspace, hides the buttons of the code as typing does. Others leave them where they are, such as Ctrl.</summary>
   void PressKey(KeyEventArgs e)
   {
      var textBefore = Editor?.Document.Version;
      _keyboard.Press(e);
      if(Editor?.Document.Version != textBefore) _codeButtons.HideUntilPointerMoves();
   }

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      ShowTheDiagramsThatAreDrawn();
   }

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _blinkingCaret.Hide();
      _watermark?.Dispose();
      _watermark = null;
   }
}
