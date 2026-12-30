using System.Text.RegularExpressions;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Differences.Versions;

///<summary>What is compared of rendered markdown: a line of a text or of code, a row of a table, or a whole diagram.</summary>
///<param name="Range">Where its text is.</param>
///<param name="Text">What a person reads.</param>
///<param name="Appearance">Describes all that a person can see of it, and where its links lead.</param>
sealed partial record RenderedLine(PlainTextRange Range, string Text, string Appearance)
{
   ///<summary>How many of the words of two lines must be in both, of as many as they have on average, for the two to be versions of one line.</summary>
   const double SmallestCommonShare = 0.4;

   HashSet<string> Words => field ??= [..WordRegex().Matches(Text).Select(it => it.Value)];

   ///<returns>Whether a person sees the same in both, with links that lead to the same places.</returns>
   public bool HasSameAppearanceAs(RenderedLine other) => Appearance == other.Appearance;

   ///<returns>Whether the line looks like a version of <paramref name="other"/>, by the words that both have.</returns>
   public bool IsSimilarTo(RenderedLine other) => Words.Count > 0 && Words.Count(other.Words.Contains) >= SmallestCommonShare * (Words.Count + other.Words.Count) / 2;

   [GeneratedRegex(@"\w+")]
   private static partial Regex WordRegex();
}
