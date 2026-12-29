using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.SpellChecking;

///<summary>Finds the words to check in a markdown text each time that it's edited: see <see cref="CheckableText"/>. It looks for them only in the blocks whose text it didn't look at the last time.</summary>
sealed class CheckableWordFinder
{
   ///<summary>What was found the last time, by the <see cref="CheckableText"/> of each block.</summary>
   Dictionary<string, IReadOnlyList<(int Start, string Word)>> _wordsByText = [];

   ///<summary>The words to check in <paramref name="rendered"/>, from the first to the last.</summary>
   ///<param name="rendered">The markdown, rendered.</param>
   ///<param name="excluded">The markdown whose words aren't checked, such as links that the application shows: they're often names of code.</param>
   internal IReadOnlyList<CheckableWord> FindIn(RenderedMarkdown rendered, IEnumerable<SourceRange> excluded)
   {
      var excludedParts = new PartsByBlock<SourceRange>(excluded.Select(it => (it, rendered.PartsShowing(it))));
      var wordsByText = new Dictionary<string, IReadOnlyList<(int Start, string Word)>>();
      List<CheckableWord> words = [..rendered.Blocks.Where(CheckableText.IsIn).SelectMany(FindInBlock)];
      _wordsByText = wordsByText;
      return words;

      IEnumerable<CheckableWord> FindInBlock(RenderedBlock block)
      {
         var text = CheckableText.Of(block, excludedParts.In(block).Select(it => it.Part));
         var found = wordsByText[text] = _wordsByText.GetValueOrDefault(text) ?? CheckableText.WordsIn(text);
         return found.Select(it => new CheckableWord(it.Word, new PartOfABlock(block, it.Start, it.Start + it.Word.Length)));
      }
   }
}
