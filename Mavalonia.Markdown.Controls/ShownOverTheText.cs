using AvaloniaEdit;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Source;

namespace Mavalonia.Markdown.Controls;

///<summary>
/// What is shown over the text of a <see cref="MarkdownEditor"/>: has both views draw it.<br/>
/// That is what the application shows, its <see cref="MarkdownEditor.Highlights"/> and <see cref="MarkdownEditor.Links"/>, which this moves with the edits of the document, the <see cref="MarkdownEditor.HighlightedMatches"/> of a <see cref="FindBar"/>, and the marks of the <see cref="MarkdownEditor.MisspelledWords"/>.
///</summary>
sealed class ShownOverTheText
{
   readonly MarkdownEditor _editor;
   readonly RenderedEditorView _renderedView;
   readonly DrawnHighlights _highlightsInTheSource;
   readonly DrawnLinks _linksInTheSource;
   readonly DrawnMisspellings _misspellingsInTheSource;

   internal ShownOverTheText(MarkdownEditor editor, RenderedEditorView renderedView, TextEditor sourceView)
   {
      _editor = editor;
      _renderedView = renderedView;
      _highlightsInTheSource = new DrawnHighlights(sourceView);
      _linksInTheSource = new DrawnLinks(sourceView, renderedView);
      _misspellingsInTheSource = new DrawnMisspellings(sourceView, renderedView);
   }

   internal void DrawTheHighlights()
   {
      IReadOnlyList<SourceHighlight> highlights = [.._editor.Highlights, .._editor.HighlightedMatches];
      _renderedView.Highlights = highlights;
      _highlightsInTheSource.Show(highlights);
   }

   internal void DrawTheLinks()
   {
      _renderedView.Links = _editor.Links;
      _linksInTheSource.Show(_editor.Links);
   }

   internal void MarkTheMisspelledWords()
   {
      _renderedView.MisspelledWords = _editor.MisspelledWords;
      _misspellingsInTheSource.Show(_editor.MisspelledWords);
   }

   ///<summary>To be done when the editor has another document: what the application shows is of the markdown of <paramref name="before"/>, and nothing is of that of <paramref name="document"/> yet.</summary>
   ///<remarks>The changes of the document are followed by a weak handler, as the document may outlive the editor and must not keep it alive.</remarks>
   internal void GoOnTo(TextDocument document, TextDocument? before)
   {
      if(before is not null) TextDocumentWeakEventManager.Changed.RemoveHandler(before, MoveWithTheText);
      TextDocumentWeakEventManager.Changed.AddHandler(document, MoveWithTheText);
      Show([], []);
   }

   void MoveWithTheText(object? sender, DocumentChangeEventArgs change)
   {
      var (highlights, links) = (_editor.Highlights, _editor.Links);
      foreach(var replacement in change.Replacements)
      {
         highlights = [..highlights.Select(it => it.MovedBy(replacement)).OfType<SourceHighlight>()];
         links = [..links.Select(it => it.MovedBy(replacement)).OfType<SourceLink>()];
      }

      Show(highlights, links);
   }

   ///<summary>Sets what is shown in place of what was, where there was any.</summary>
   void Show(IReadOnlyList<SourceHighlight> highlights, IReadOnlyList<SourceLink> links)
   {
      if(_editor.Highlights.Count > 0) _editor.SetCurrentValue(MarkdownEditor.HighlightsProperty, highlights);
      if(_editor.Links.Count > 0) _editor.SetCurrentValue(MarkdownEditor.LinksProperty, links);
   }
}
