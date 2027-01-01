using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>Short documents, most of which nobody would think of, and the edits to make in them.</summary>
///<param name="Name">What the program's arguments call the set.</param>
///<param name="Beginnings">What the documents start with. Each is followed by every sequence of <paramref name="Length"/> of <paramref name="Tokens"/>.</param>
///<param name="Tokens">Pieces of markdown, such as a letter or a marker of a list.</param>
///<param name="Length">How many tokens there are in a sequence.</param>
///<param name="SelectsText">Whether the edits are made with each stretch of the text selected. Otherwise they are made with the caret at the start and at the end of each block.</param>
///<param name="Edits">What is done in each document.</param>
sealed record DocumentSet(string Name, IReadOnlyList<string> Beginnings, IReadOnlyList<string> Tokens, int Length, bool SelectsText, IReadOnlyList<Edit> Edits)
{
   ///<summary>The token that is another letter each time: a, then b and so on, so that it's seen where text has gone. The letters of <see cref="Beginnings"/> are p and q, and edits write x and y.</summary>
   const string Letter = "a";

   internal static readonly IReadOnlyList<DocumentSet> All =
   [
      new("lists", ["", "- p\n  - ", "- p\n    - ", "- p\n\t- q\n", "> - p\n>   ", "1. p\n\n"], [Letter, "\n", "\n\n", "- ", "1. ", "  ", "\t", "> ", "---", "[ ] "], 4, SelectsText: false, [..Edit.OfBlocks, Edit.PasteAList, Edit.TypeX]),
      new("tables", ["| p | q |\n|---|---|\n| ", "- | p |\n  |---|\n", "| p |\n|---|\n| q |\n"], [Letter, " ", "\n", "|", "\\", "*", "- "], 4, SelectsText: false, [..Edit.OfBlocks, ..Edit.OfText]),
      new("formats", ["", "p *q", "**p"], [Letter, " ", "*", "**", "_", "~~", "`", "(", ")", "."], 4, SelectsText: true, [Edit.Backspace, ..Edit.OfText, ..Edit.OfFormats]),
      new("paths", ["", "p *C:\\q"], [Letter, " ", "C:\\", "\\", "_", "*", ".", "|", "[", "](u)"], 4, SelectsText: true, [Edit.Backspace, ..Edit.OfText]),
      new("paragraphs", ["", "p *q", "*(p"], [Letter, "\n", "\n\n", "*", "**", "`", "(", "\\", "- "], 4, SelectsText: true, [Edit.Backspace, Edit.NewBlock, Edit.LineBreak, Edit.TypeX, ..Edit.OfFormats])
   ];

   internal static DocumentSet Find(string name) => All.FirstOrDefault(it => it.Name == name) ?? throw new ArgumentException($"There is no set of documents called {name}. There are {string.Join(", ", All.Select(it => it.Name))}.");

   internal IEnumerable<string> Documents
   {
      get
      {
         IEnumerable<IReadOnlyList<string>> sequences = [[]];
         for(var length = 0; length < Length; length++)
            sequences = sequences.SelectMany(it => Tokens.Where(token => token != Letter || it is not [.., Letter]), (it, token) => (IReadOnlyList<string>)[..it, token]);

         return sequences.Select(WithTheirLetters).SelectMany(_ => Beginnings, (it, beginning) => beginning + it).Distinct();
      }
   }

   ///<summary>Every eleventh of <see cref="Documents"/>: eleven has no divisor in common with how many beginnings or tokens any set has. With such a divisor, some of them would be in none of these documents.</summary>
   internal IEnumerable<string> Sample => Documents.Where((_, number) => number % 11 == 0);

   static string WithTheirLetters(IReadOnlyList<string> tokens)
   {
      var letter = 'a';
      return string.Concat(tokens.Select(it => it == Letter ? letter++.ToString() : it));
   }

   internal IEnumerable<EditCase> CasesIn(string document)
   {
      var rendered = RenderedMarkdown.Of(document);
      return from selection in SelectionsIn(rendered)
             let text = SelectedText.Of(rendered, selection.Start, selection.End)
             from edit in Edits
             select new EditCase(this, document, new TextSelection(selection.Start.Offset, selection.End.Offset), edit, edit.GetExpectedText(text));
   }

   IEnumerable<(RenderedPosition Start, RenderedPosition End)> SelectionsIn(RenderedMarkdown rendered)
   {
      var positions = rendered.Blocks.SelectMany(block => Enumerable.Range(0, block.Text.Length + 1).Where(it => SelectsText || it == 0 || it == block.Text.Length).Select(it => new RenderedPosition(block, it))).DistinctBy(it => it.Offset).ToList();
      return SelectsText
                ? positions.SelectMany((start, number) => positions.Skip(number + 1).Select(end => (start, end)))
                : positions.Select(it => (it, it));
   }
}
