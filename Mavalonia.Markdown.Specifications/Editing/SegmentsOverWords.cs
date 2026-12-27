using System.Text.RegularExpressions;
using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>A <see cref="TextSegment"/> over each word of a document, as an application has them over what it has attached something to. They follow the changes of the document.</summary>
partial class SegmentsOverWords
{
   readonly TextDocument _document;
   readonly IReadOnlyList<(TextSegment Segment, string Word)> _words;

   internal SegmentsOverWords(TextDocument document)
   {
      _document = document;
      _words = [..Word().Matches(document.Text).Select(it => (new TextSegment { StartOffset = it.Index, Length = it.Length }, it.Value))];

      var segments = new TextSegmentCollection<TextSegment>();
      foreach(var (segment, _) in _words) segments.Add(segment);
      document.Changed += (_, change) => segments.UpdateOffsets(change);
   }

   ///<summary>The words whose segment is over something else now.</summary>
   internal IReadOnlyList<string> ThatAreLost => [.._words.Where(it => _document.GetText(it.Segment) != it.Word).Select(it => it.Word)];

   ///<summary>Not the <c>x</c> of a ticked box, which goes away when the task is made a paragraph.</summary>
   [GeneratedRegex(@"(?<!\[)[a-z]+")]
   private static partial Regex Word();
}
