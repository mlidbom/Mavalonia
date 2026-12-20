using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Input;
using Avalonia.Media;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Controls.Formatting;
using Mavalonia.Markdown.Controls.Rendered.Input;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Shows a markdown document as it is rendered, and lets a person edit it there.</summary>
public partial class RenderedEditorView : RenderedMarkdownView, IHasFormattingKeys
{
   readonly BlinkingCaret _blinkingCaret;
   readonly KeyboardInput _keyboard;
   readonly InputMethodClient _inputMethod;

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
         if(field is not null) field.Changed += ShowTheChange;
         InvalidateWhatIsShown();
      }
   }

   internal override SelectableMarkdown? Shown => Editor;

   internal IClipboardInput ClipboardInput { get; }

   ///<summary>What is highlighted, the uppermost last: see <see cref="MarkdownEditor.Highlights"/>.</summary>
   internal IReadOnlyList<SourceHighlight> Highlights
   {
      get;
      set
      {
         field = value;
         InvalidateVisual();
      }
   } = [];

   ///<summary>The parts of the blocks that the <see cref="Highlights"/> were last found in, with what they were found in. Null until they're first drawn.</summary>
   HighlightsInTheBlocks? _highlightsAsShown;

   private protected override PartsByBlock<IBrush> HighlightsToDraw
   {
      get
      {
         if(Editor is not {} editor) return PartsByBlock<IBrush>.None;
         if(_highlightsAsShown?.AreOf(editor.Rendered, Highlights) != true) _highlightsAsShown = new HighlightsInTheBlocks(editor.Rendered, Highlights);
         return _highlightsAsShown.Backgrounds;
      }
   }

   ///<summary>Highlights as they're found in the blocks of what is rendered: once, for each frame that is drawn until either changes.</summary>
   sealed class HighlightsInTheBlocks
   {
      readonly RenderedMarkdown _rendered;
      readonly IReadOnlyList<SourceHighlight> _highlights;

      internal HighlightsInTheBlocks(RenderedMarkdown rendered, IReadOnlyList<SourceHighlight> highlights)
      {
         _rendered = rendered;
         _highlights = highlights;
         Backgrounds = new PartsByBlock<IBrush>(highlights.Select(it => (it.Background, rendered.PartsShowing(it.Range))));
      }

      internal PartsByBlock<IBrush> Backgrounds { get; }

      ///<summary>Whether they're of <paramref name="rendered"/>, and are the very <paramref name="highlights"/>: a list that is set anew is found anew, whatever it holds.</summary>
      internal bool AreOf(RenderedMarkdown rendered, IReadOnlyList<SourceHighlight> highlights) => rendered == _rendered && ReferenceEquals(highlights, _highlights);
   }

   void ShowTheChange(object? sender, EventArgs e)
   {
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

   ///<summary>A link is text to put the caret in, unless the keys are pressed that links are followed with in any editor.</summary>
   internal override void PointAt(Point point, KeyModifiers modifiers) => Cursor = modifiers == this.Hotkeys.CommandModifiers && TargetAt(point) is not null ? Cursors.OfALink : Cursors.OfText;

   protected override void OnTextInput(TextInputEventArgs e) => _keyboard.Type(e);
   protected override void OnKeyDown(KeyEventArgs e) => _keyboard.Press(e);

   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _blinkingCaret.Hide();
      _watermark?.Dispose();
      _watermark = null;
   }
}
