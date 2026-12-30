using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which diffs are shown side by side in a text that a person writes: all of them or none, but for those that the person has switched to the other layout.</summary>
sealed record ShownDiffs
{
   internal static readonly ShownDiffs None = new();

   ///<summary>Whether a diff is shown side by side that the person hasn't switched.</summary>
   internal bool AreSideBySide { get; init; }

   ///<summary>The blocks of the diffs that the person has switched.</summary>
   ImmutableList<SourceRange> Switched { get; init; } = [];

   internal bool AreAny => AreSideBySide || Switched.Count > 0;

   ///<summary>Whether they are the same diffs, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownDiffs? other) => other is not null && AreSideBySide == other.AreSideBySide && Switched.SequenceEqual(other.Switched);

   public override int GetHashCode() => HashCode.Combine(AreSideBySide, Switched.Count);

   internal bool Include(CodeBlock code) => code.DescribesDiff && AreSideBySide != IsSwitched(code);

   bool IsSwitched(CodeBlock code) => Switched.Any(it => it.Overlaps(code.Source));

   ///<summary>The same, but for <paramref name="diff"/>, which a person wants shown side by side, or as it's written, whatever the others are.</summary>
   internal ShownDiffs With(CodeBlock diff, bool isSideBySide)
   {
      var others = Switched.RemoveAll(it => it.Overlaps(diff.Source));
      return this with { Switched = isSideBySide == AreSideBySide ? others : others.Add(diff.Source) };
   }

   ///<summary>Those that are shown side by side after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says.</summary>
   internal ShownDiffs AfterReplacing(SourceRange replaced, int length) => Switched.IsEmpty ? this : this with { Switched = [..Switched.Select(it => it.After(replaced, length)).Where(it => it.Length > 0)] };
}
