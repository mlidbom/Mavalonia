using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which diffs are shown side by side in a text that a person writes: all of them or none, but for those that the person has switched, each of which stays as they chose, whatever the others become.</summary>
sealed record ShownDiffs
{
   internal static readonly ShownDiffs None = new();

   ///<summary>Whether a diff is shown side by side that the person hasn't switched.</summary>
   internal bool AreSideBySide { get; init; }

   ImmutableList<SwitchedDiff> Switched { get; init; } = [];

   internal bool AreAny => AreSideBySide || Switched.Any(it => it.IsSideBySide);

   ///<summary>Whether they are the same diffs, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownDiffs? other) => other is not null && AreSideBySide == other.AreSideBySide && Switched.SequenceEqual(other.Switched);

   public override int GetHashCode() => HashCode.Combine(AreSideBySide, Switched.Count);

   internal bool Include(CodeBlock code) => code.DescribesDiff && (Switched.Find(it => it.Block.Overlaps(code.Source))?.IsSideBySide ?? AreSideBySide);

   ///<summary>The same, but for <paramref name="diff"/>, which a person wants shown side by side, or as it's written, whatever the others are.</summary>
   internal ShownDiffs With(CodeBlock diff, bool isSideBySide) =>
      this with { Switched = Switched.RemoveAll(it => it.Block.Overlaps(diff.Source)).Add(new SwitchedDiff(diff.Source, isSideBySide)) };

   ///<summary>Those that are shown side by side after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says.</summary>
   internal ShownDiffs AfterReplacing(SourceRange replaced, int length) => Switched.IsEmpty ? this : this with { Switched = [..Switched.Select(it => it with { Block = it.Block.After(replaced, length) }).Where(it => it.Block.Length > 0)] };

   ///<summary>A diff that the person has switched.</summary>
   ///<param name="Block">The block of it.</param>
   ///<param name="IsSideBySide">Whether they chose to have it side by side, rather than as it's written.</param>
   sealed record SwitchedDiff(SourceRange Block, bool IsSideBySide);
}
