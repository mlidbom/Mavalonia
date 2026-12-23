using JetBrains.Annotations;

namespace Mavalonia.Markdown.Rendering;

///<summary>What counts as markup in a text.</summary>
public sealed class MarkdownDialect
{
   ///<summary>For text that a person is writing. What people type without meaning it as markup isn't any: a line under a text doesn't make that a heading, nor do spaces before it make it code.<br/>
   /// Where a person can write, a blank line is an empty paragraph, or the empty last line of the paragraph before it.<br/>
   /// Every backslash of a path on Windows, such as <c>C:\Dev\_worktrees</c>, is shown, where CommonMark takes one before punctuation for an escape.</summary>
   [PublicAPI]
   public static readonly MarkdownDialect ForEditing = new(canHaveFrontMatter: true);

   ///<summary>For text that is only read. All that GitHub shows is shown, such as headings that are underlined, bare URLs as links, tasks as boxes, and alerts. Comments aren't.<br/>
   /// Unlike on GitHub, the empty lines that a person wrote between blocks, where the text was <see cref="ForEditing"/>, are shown too: so text looks as it did while it was written.<br/>
   /// Of the blank lines between two blocks, every other one after the first is an empty paragraph. After a paragraph, the first of an even number is its empty last line instead, and every other one after the second an empty paragraph.<br/>
   /// Those before the first block and after the last are not shown.<br/>
   /// Nor does GitHub show every backslash of a path on Windows, such as <c>C:\Dev\_worktrees</c>. Here they are shown.</summary>
   public static readonly MarkdownDialect ForReading = new(canHaveFrontMatter: true);

   ///<summary>For text that isn't markdown. Nothing in it is markup.</summary>
   public static readonly MarkdownDialect PlainText = new(canHaveFrontMatter: false);

   MarkdownDialect(bool canHaveFrontMatter)
   {
      WithoutFrontMatter = this;
      WithFrontMatter = canHaveFrontMatter ? new MarkdownDialect(withoutFrontMatter: this) : this;
   }

   MarkdownDialect(MarkdownDialect withoutFrontMatter)
   {
      WithoutFrontMatter = withoutFrontMatter;
      WithFrontMatter = this;
   }

   ///<summary>This dialect, in which YAML between two <c>---</c> lines at the very start of a text is front matter, as in a skill: shown as YAML code.<br/>
   /// <see cref="PlainText"/> has none.</summary>
   ///<remarks>What a view that reads front matter shows: so <c>RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading.WithFrontMatter)</c>,<br/>
   /// such as off the UI thread, has the same <see cref="RenderedMarkdown.PlainText"/> as a <c>MarkdownView</c> with <c>ReadsFrontMatter</c> on.</remarks>
   [PublicAPI]
   public MarkdownDialect WithFrontMatter { get; }

   ///<summary>This dialect, in which a <c>---</c> at the very start of a text is a line across the page, as anywhere else.</summary>
   internal MarkdownDialect WithoutFrontMatter { get; }

   internal bool ReadsFrontMatter => WithoutFrontMatter != this;

   internal bool IsForReading => WithoutFrontMatter == ForReading;
}
