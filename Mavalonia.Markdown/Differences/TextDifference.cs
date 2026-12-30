using JetBrains.Annotations;

namespace Mavalonia.Markdown.Differences;

///<summary>How one text differs from another, line by line.</summary>
public sealed class TextDifference
{
   TextDifference(IReadOnlyList<DifferenceLine> lines) => Lines = lines;

   ///<summary>The lines of both texts, from the first to the last. Where some were replaced, those that were removed are before those that were added.</summary>
   public IReadOnlyList<DifferenceLine> Lines { get; }

   ///<summary>How many of the <see cref="Lines"/> only the latter text has.</summary>
   [PublicAPI]
   public int LinesAdded => Lines.Count(it => it.Kind == DifferenceKind.Added);

   ///<summary>How <paramref name="after"/> differs from <paramref name="before"/>.</summary>
   public static TextDifference From(string before, string after) => new([..SequenceDifference.Find(SplitLines(before), SplitLines(after), string.Equals).Select(it => new DifferenceLine(it.Kind, it.Latest))]);

   ///<summary>The difference of a text that there was none of before: all of its lines were added.</summary>
   [PublicAPI]
   public static TextDifference FromNewFile(string content) => From("", content);

   ///<returns>The same difference, with the changed words marked in the lines that replace similar ones.</returns>
   public TextDifference WithChangedWords() => new([..Sections.SelectMany(it => it[0].IsChanged ? new WordDifference(it).Lines : it)]);

   ///<summary>The <see cref="Lines"/>, divided where changed ones follow unchanged ones and the other way around.</summary>
   IEnumerable<IReadOnlyList<DifferenceLine>> Sections
   {
      get
      {
         var section = new List<DifferenceLine>();
         foreach(var line in Lines)
         {
            if(section.Count > 0 && section[0].IsChanged != line.IsChanged)
            {
               yield return section;
               section = [];
            }

            section.Add(line);
         }

         if(section.Count > 0) yield return section;
      }
   }

   static string[] SplitLines(string text) => text.Length == 0 ? [] : text.ReplaceLineEndings("\n").TrimEnd('\n').Split('\n');
}
