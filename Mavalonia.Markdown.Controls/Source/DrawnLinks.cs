using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>Draws the <see cref="MarkdownEditor.Links"/> in the source view as the rendered view draws them: in their colour, and underlined.</summary>
sealed class DrawnLinks : DocumentColorizingTransformer
{
   readonly TextView _view;
   readonly RenderedEditorView _renderedView;
   IReadOnlyList<SourceLink> _links = [];

   ///<summary>The colour that links without one of their own were last drawn in. Null until any links are drawn.</summary>
   IBrush? _colourLastDrawnIn;

   ///<param name="editor">The source view.</param>
   ///<param name="renderedView">The view whose colour of links they're drawn in too.</param>
   internal DrawnLinks(TextEditor editor, RenderedEditorView renderedView)
   {
      _view = editor.TextArea.TextView;
      _view.LineTransformers.Add(this);
      _renderedView = renderedView;
      renderedView.WhenEffectiveLinkForegroundMayHaveChanged(DrawAnewWhenTheColourOfLinksIsAnother);
   }

   internal void Show(IReadOnlyList<SourceLink> links)
   {
      if(links.SequenceEqual(_links)) return;

      _links = links;
      _view.Redraw();
   }

   void DrawAnewWhenTheColourOfLinksIsAnother()
   {
      if(_links.Count > 0 && !Equals(_renderedView.EffectiveLinkForeground, _colourLastDrawnIn)) _view.Redraw();
   }

   protected override void ColorizeLine(DocumentLine line)
   {
      if(_links.Count == 0) return;

      var colourOfLinks = _renderedView.EffectiveLinkForeground;
      foreach(var stretch in StretchesIn(new SourceRange(line.Offset, line.EndOffset))) ChangeLinePart(stretch.Start, stretch.End, element => DrawAsALink(element, stretch.Looks, colourOfLinks));
      _colourLastDrawnIn = colourOfLinks;
   }

   ///<summary>The stretches of <paramref name="line"/> that are drawn as links, by their offsets in the document.</summary>
   IEnumerable<LinkedStretches.Stretch> StretchesIn(SourceRange line) =>
      LinkedStretches.Of(_links.Where(it => it.Range.Overlaps(line))
                               .Select(it => new LinkedStretches.Stretch(it.Range.Start, it.Range.End, LinkOfTheApplication.Of(it).Looks)))
                     .Between(line.Start, line.End);

   ///<summary>What is shown instead of chars, such as a tab, stays as it is.</summary>
   void DrawAsALink(VisualLineElement element, LinkLooks looks, IBrush colourOfLinks)
   {
      if(element is VisualLineText text) CurrentContext.VisualLine.ReplaceElement(CurrentElements.IndexOf(element), new TextOfALink(text, looks, colourOfLinks));
   }
}
