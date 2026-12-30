using Mavalonia.Markdown.Diffs;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>A block of code: what is between two fences such as <c>```</c>, or, where markdown is only read, lines that are indented.<br/>
/// Front matter is one too, of YAML, where the dialect reads it: what is between two <c>---</c> lines at the very start of a text.</summary>
public class CodeBlock : RenderedBlock
{
   ///<summary>The fence that we write. A person may write another.</summary>
   internal const string Fence = "```";

   ///<summary>As we write it. A fence may say it in any case.</summary>
   internal const string LanguageOfDiagrams = "mermaid";

   readonly Lazy<Diff?> _diff;

   internal CodeBlock(BlockContainers containers, RenderedText text, SourceRange source, string language, bool hasNoLine) : base(containers, text, source)
   {
      Language = language;
      HasNoLine = hasNoLine;
      _diff = new Lazy<Diff?>(() => IsInLanguageOfDiffs ? Diff.Read(Text.Value) : null);
   }

   ///<summary>The language that the opening fence says the code is in. Empty when it says none.</summary>
   public string Language { get; }

   ///<summary>The language alone, in capitals, as a fence may say it in any case. What follows it, as in <c>cs title="x"</c>, says something else.</summary>
   internal string NameOfTheLanguage => Language.Split([' ', ',', '{'], 2)[0].ToUpperInvariant();

   ///<summary>Whether a fence can say <paramref name="language"/> as the language of the code after it: whether what is read of such a fence is the same word again.</summary>
   ///<remarks>Not when it has white space, a backtick, a comma or a <c>{</c>, which end the word or the fence, nor when it has an escape or an entity, which is read as what it stands for.</remarks>
   internal static bool CanSayTheLanguage(string language) => language.Length > 0 && !language.Any(char.IsWhiteSpace) && IsReadAsItIsWritten(language);

   static bool IsReadAsItIsWritten(string language) =>
      RenderedMarkdown.Of($"{Fence}{language}\n{Fence}").Blocks is [CodeBlock block] && block.Language == language && block.NameOfTheLanguage.Equals(language, StringComparison.OrdinalIgnoreCase);

   ///<summary>Where the characters of the fence that it starts with end in the markdown, which is where the language is said. Null when it doesn't start with a fence, as front matter doesn't.</summary>
   internal int? EndOfTheOpeningFence { get; init; }

   ///<summary>Whether a fence ends it. Code that none ends goes on to the end of the markdown, such as while it's still being written.</summary>
   internal bool IsEndedByAFence { get; init; }

   ///<summary>Whether it's in the language that diagrams are described in, whatever it says.</summary>
   internal bool IsInTheLanguageOfDiagrams => NameOfTheLanguage.Equals(LanguageOfDiagrams, StringComparison.OrdinalIgnoreCase);

   ///<summary>Whether it's to be shown as a diagram, if what it describes can be drawn. Not while it's still being written, when each new line would be another diagram.</summary>
   internal bool DescribesDiagram => IsInTheLanguageOfDiagrams && IsEndedByAFence && !string.IsNullOrWhiteSpace(Text.Value);

   ///<summary>Whether it's in the language <c>diff</c>, which may be called <c>patch</c> too, whatever it says.</summary>
   bool IsInLanguageOfDiffs => NameOfTheLanguage is "DIFF" or "PATCH";

   ///<summary>What was changed, when it's in the language <c>diff</c>. Null when it isn't, or says nothing about what was removed or added.</summary>
   internal Diff? Diff => _diff.Value;

   ///<summary>Whether it can be shown as the two sides of a change. Not while it's still being written, when each new line would be another change.</summary>
   internal bool DescribesDiff => IsEndedByAFence && Diff is not null;

   ///<summary>Whether there is a <see cref="VisualizedCodeBlock"/> of it. It may still be shown as code, such as while a person writes it.</summary>
   internal bool CanBeVisualized => DescribesDiagram || DescribesDiff;

   ///<summary>Whether its text is code, to be copied and opened as such.</summary>
   internal virtual bool HasCode => true;

   ///<summary>Whether there is no line between the fences, not even an empty one, so that the first line of code has to be added before any can be written.</summary>
   internal bool HasNoLine { get; }

   internal override bool IsTheSameKindAs(RenderedBlock other) => other is CodeBlock;
}
