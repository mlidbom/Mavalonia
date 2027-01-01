namespace Mavalonia.Markdown.Editing.Comparison.Cases;

///<summary>Makes markdown of every sequence of a number of tokens, which are pieces of markdown such as a letter or a marker of a list.</summary>
static class TokenSequences
{
   ///<summary>
   /// The token that is another letter each time: a, then b and so on, so that it's seen where text has gone.<br/>
   /// The letters of <see cref="DocumentSet.Beginnings"/> are p and q, and edits write x and y.
   ///</summary>
   internal const string Letter = "a";

   internal static IEnumerable<string> Create(IReadOnlyList<string> tokens, int length) => CreateSequences(tokens, length).Select(WriteMarkdown);

   static IEnumerable<IReadOnlyList<string>> CreateSequences(IReadOnlyList<string> tokens, int length) =>
      length == 0
         ? [[]]
         : CreateSequences(tokens, length - 1).SelectMany(sequence => tokens.Where(it => CanFollow(sequence, it)), (sequence, token) => (IReadOnlyList<string>)[..sequence, token]);

   static bool CanFollow(IReadOnlyList<string> sequence, string token) => token != Letter || sequence is not [.., Letter];

   static string WriteMarkdown(IReadOnlyList<string> sequence)
   {
      var letter = 'a';
      return string.Concat(sequence.Select(it => it == Letter ? letter++.ToString() : it));
   }
}
