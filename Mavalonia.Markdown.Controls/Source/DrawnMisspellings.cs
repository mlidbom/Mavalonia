using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.SpellChecking;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>Marks the <see cref="MarkdownEditor.MisspelledWords"/> in the source view as the rendered view marks them.</summary>
sealed class DrawnMisspellings : IBackgroundRenderer
{
   readonly TextEditor _editor;
   readonly RenderedEditorView _renderedView;
   IReadOnlyList<SourceRange> _words = [];

   ///<param name="editor">The source view.</param>
   ///<param name="renderedView">The view whose colour of what is wrong they're marked in too.</param>
   internal DrawnMisspellings(TextEditor editor, RenderedEditorView renderedView)
   {
      _editor = editor;
      _renderedView = renderedView;
      View.BackgroundRenderers.Add(this);
   }

   TextView View => _editor.TextArea.TextView;

   internal void Show(IReadOnlyList<SourceRange> words)
   {
      _words = words;
      View.InvalidateLayer(Layer);
   }

   ///<summary>Over the selection, whose layer is below it, so that the marks keep their colour in what is selected.</summary>
   public KnownLayer Layer => KnownLayer.Text;

   public void Draw(TextView textView, DrawingContext drawingContext)
   {
      if(_words.Count == 0 || textView is not { VisualLinesValid: true, VisualLines.Count: > 0 }) return;

      var shown = new SourceRange(textView.VisualLines[0].FirstDocumentLine.Offset, textView.VisualLines[^1].LastDocumentLine.EndOffset);
      var brush = _renderedView.Appearance.BrushOfErrors;
      foreach(var word in _words.Where(it => it.Overlaps(shown)))
         foreach(var bounds in BackgroundGeometryBuilder.GetRectsForSegment(textView, new TextSegment { StartOffset = word.Start, EndOffset = word.End }))
            WavyUnderline.Draw(drawingContext, bounds, _editor.FontSize, brush);
   }
}
