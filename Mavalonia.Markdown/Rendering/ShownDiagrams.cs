using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering;

///<summary>Which code is shown as the diagram that it describes in a text that a person writes: all that a diagram can be drawn of, but for the code that the person is writing.</summary>
sealed record ShownDiagrams
{
   internal static readonly ShownDiagrams None = new();

   ///<summary>The descriptions that a diagram can be drawn of, as far as that is known.</summary>
   internal ImmutableHashSet<string> Drawable { get; init; } = [];

   ///<summary>The block of code that the person is writing, which is shown as code. Null when they're writing in none.</summary>
   internal SourceRange? Written { get; init; }

   internal bool AreAny => Drawable.Count > 0;

   ///<summary>Whether they are the same diagrams, for two dialects that read the same to be equal.</summary>
   public bool Equals(ShownDiagrams? other) => other is not null && Written == other.Written && Drawable.SetEquals(other.Drawable);

   public override int GetHashCode() => HashCode.Combine(Drawable.Count, Written);

   ///<summary><paramref name="blocks"/>, with a <see cref="DiagramBlock"/> for each block of code that is shown as a diagram, and the code itself for each that isn't. The same list when all of them are right already.</summary>
   internal IReadOnlyList<RenderedBlock> ShownIn(IReadOnlyList<RenderedBlock> blocks) => blocks.All(it => Shown(it) == it) ? blocks : [..blocks.Select(Shown)];

   RenderedBlock Shown(RenderedBlock block) => block switch
   {
      DiagramBlock diagram => Include(diagram) ? diagram : diagram.Code,
      CodeBlock code when Include(code) => new DiagramBlock(code),
      _ => block
   };

   bool Include(CodeBlock code) => AreAny && code.DescribesADiagram && Drawable.Contains(code.Text.Value) && Written?.Overlaps(code.Source) != true;

   ///<summary>Those that are shown after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says: the code that is written stays shown as code with each char that is typed in it.</summary>
   internal ShownDiagrams AfterReplacing(SourceRange replaced, int length) => Written is {} written ? this with { Written = written.After(replaced, length) } : this;
}
