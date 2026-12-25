using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>Draws the <see cref="MarkdownEditor.Highlights"/>, and the <see cref="MarkdownEditor.HighlightedMatches"/> over them, behind the markdown in the source view, as the rendered view draws them behind its text.</summary>
sealed class DrawnHighlights : IBackgroundRenderer
{
   readonly TextView _view;
   IReadOnlyList<SourceHighlight> _highlights = [];

   internal DrawnHighlights(TextEditor editor)
   {
      _view = editor.TextArea.TextView;
      _view.BackgroundRenderers.Add(this);
   }

   internal void Show(IReadOnlyList<SourceHighlight> highlights)
   {
      _highlights = highlights;
      _view.InvalidateLayer(Layer);
   }

   ///<summary>Under the selection, which is drawn after what is drawn of its layer.</summary>
   public KnownLayer Layer => KnownLayer.Selection;

   public void Draw(TextView textView, DrawingContext drawingContext)
   {
      if(_highlights.Count == 0 || textView is not { VisualLinesValid: true, VisualLines.Count: > 0, Document: {} document }) return;

      var shown = new SourceRange(textView.VisualLines[0].FirstDocumentLine.Offset, textView.VisualLines[^1].LastDocumentLine.EndOffset);
      foreach(var highlight in _highlights.Where(it => it.Range.Overlaps(shown)))
      {
         var geometry = new BackgroundGeometryBuilder { AlignToWholePixels = true, CornerRadius = 2 };
         geometry.AddSegment(textView, SegmentOf(highlight.Range, document));
         if(geometry.CreateGeometry() is {} drawn) drawingContext.DrawGeometry(highlight.Background, null, drawn);
      }
   }

   ///<summary>The part of <paramref name="range"/> that is in <paramref name="document"/>: nothing is drawn of what is beyond its text.</summary>
   static TextSegment SegmentOf(SourceRange range, TextDocument document)
   {
      var start = Math.Clamp(range.Start, 0, document.TextLength);
      return new TextSegment { StartOffset = start, Length = Math.Clamp(range.End, start, document.TextLength) - start };
   }
}
