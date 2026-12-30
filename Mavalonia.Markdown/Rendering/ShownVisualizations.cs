using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which code is shown as its visualization in a text that a person writes, but for the code that the person is writing: all that a diagram can be drawn of, and the diffs that are shown side by side.</summary>
sealed record ShownVisualizations
{
   internal static readonly ShownVisualizations None = new();

   ///<summary>The descriptions that a diagram can be drawn of, as far as that is known.</summary>
   internal ImmutableHashSet<string> DrawableDiagrams { get; init; } = [];

   internal ShownDiffs Diffs { get; init; } = ShownDiffs.None;

   ///<summary>The block of code that the person is writing, which is shown as code. Null when they're writing in none.</summary>
   internal SourceRange? Written { get; init; }

   internal bool AreAny => DrawableDiagrams.Count > 0 || Diffs.AreAny;

   ///<summary>Whether they are the same, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownVisualizations? other) => other is not null && Written == other.Written && Diffs == other.Diffs && DrawableDiagrams.SetEquals(other.DrawableDiagrams);

   public override int GetHashCode() => HashCode.Combine(DrawableDiagrams.Count, Diffs, Written);

   ///<summary><paramref name="blocks"/>, with a <see cref="VisualizedCodeBlock"/> for each block of code that is shown as one, and the code itself for each that isn't. The same list when all of them are right already.</summary>
   internal IReadOnlyList<RenderedBlock> ShownIn(IReadOnlyList<RenderedBlock> blocks) => blocks.All(it => Shown(it) == it) ? blocks : [..blocks.Select(Shown)];

   RenderedBlock Shown(RenderedBlock block) => block switch
   {
      VisualizedCodeBlock visualization => Include(visualization) ? visualization : visualization.Code,
      CodeBlock code when Include(code) => VisualizedCodeBlock.Of(code),
      _ => block
   };

   bool Include(CodeBlock code) => AreAny && Written?.Overlaps(code.Source) != true && (code.DescribesDiagram ? DrawableDiagrams.Contains(code.Text.Value) : Diffs.Include(code));

   ///<summary>Those that are shown after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says: the code that is written stays shown as code with each char that is typed in it.</summary>
   internal ShownVisualizations AfterReplacing(SourceRange replaced, int length) => this with { Written = Written?.After(replaced, length), Diffs = Diffs.AfterReplacing(replaced, length) };
}
