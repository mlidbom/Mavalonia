using JetBrains.Annotations;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Rendering;

///<summary>What counts as markup in a text.</summary>
public sealed record MarkdownDialect
{
   ///<summary>For text that a person is writing. What people type without meaning it as markup isn't any: a line under a text doesn't make that a heading, nor do spaces before it make it code.<br/>
   /// Where a person can write, a blank line is an empty paragraph, or the empty last line of the paragraph before it.<br/>
   /// A task is a <see cref="TaskParagraph"/>, whose text doesn't have its box.<br/>
   /// Every backslash of a path on Windows, such as <c>C:\Dev\_worktrees</c>, is shown, where CommonMark takes one before punctuation for an escape.</summary>
   [PublicAPI]
   public static readonly MarkdownDialect ForEditing = new(Use.Editing);

   ///<summary>For text that is only read. All that GitHub shows is shown, such as headings that are underlined, bare URLs as links, tasks as boxes, and alerts. Comments aren't.<br/>
   /// Unlike on GitHub, the empty lines that a person wrote between blocks, where the text was <see cref="ForEditing"/>, are shown too: so text looks as it did while it was written.<br/>
   /// Of the blank lines between two blocks, every other one after the first is an empty paragraph. After a paragraph, the first of an even number is its empty last line instead, and every other one after the second an empty paragraph.<br/>
   /// Those before the first block and after the last are not shown.<br/>
   /// Nor does GitHub show every backslash of a path on Windows, such as <c>C:\Dev\_worktrees</c>. Here they are shown.</summary>
   public static readonly MarkdownDialect ForReading = new(Use.Reading);

   ///<summary>For text that isn't markdown. Nothing in it is markup.</summary>
   public static readonly MarkdownDialect PlainText = new(Use.ShowingPlainText);

   readonly Use _use;

   MarkdownDialect(Use use) => _use = use;

   ///<summary>This dialect, in which YAML between two <c>---</c> lines at the very start of a text is front matter, as in a skill: shown as YAML code.<br/>
   /// <see cref="PlainText"/> has none.</summary>
   ///<remarks>What a view that reads front matter shows: so <c>RenderedMarkdown.Of(markdown, MarkdownDialect.ForReading.WithFrontMatter)</c>,<br/>
   /// such as off the UI thread, has the same <see cref="RenderedMarkdown.PlainText"/> as a <c>MarkdownView</c> with <c>ReadsFrontMatter</c> on.</remarks>
   [PublicAPI]
   public MarkdownDialect WithFrontMatter => IsMarkdown ? this with { ReadsFrontMatter = true } : this;

   ///<summary>This dialect, in which a line such as <c>[!code-csharp[](file.cs#region)]</c> includes code from a file, as in docfx: it's a <see cref="Blocks.CodeInclusionLine"/>.<br/>
   /// In <see cref="PlainText"/>, it's text as any other.</summary>
   ///<remarks>What a <c>MarkdownView</c> or <c>MarkdownEditor</c> that has <c>CodeFiles</c> reads.</remarks>
   [PublicAPI]
   public MarkdownDialect WithIncludedCode => IsMarkdown ? this with { IncludesCode = true } : this;

   ///<summary>Such as <c>ForReading.WithFrontMatter</c>.</summary>
   ///<remarks>The one that a record has by itself would never end: each dialect has others as its properties.</remarks>
   public override string ToString() => $"{_use switch { Use.Editing => nameof(ForEditing), Use.Reading => nameof(ForReading), _ => nameof(PlainText) }}{(ReadsFrontMatter ? $".{nameof(WithFrontMatter)}" : "")}{(IncludesCode ? $".{nameof(WithIncludedCode)}" : "")}{(Objects.AreAny ? $".{nameof(WithObjects)}" : "")}{(Visualizations.AreAny ? $".{nameof(WithVisualizations)}" : "")}";

   internal bool ReadsFrontMatter { get; private init; }

   ///<summary>This dialect, in which no text has front matter.</summary>
   internal MarkdownDialect WithoutFrontMatter => this with { ReadsFrontMatter = false };

   internal bool IncludesCode { get; private init; }

   ///<summary>Which images are shown, and which links the application draws, where a person writes. In a text that is only read, it says nothing: all images are shown there, or else described, and the view decides which links are drawn.</summary>
   internal ShownObjects Objects { get; private init; } = ShownObjects.None;

   ///<summary>This dialect, with <paramref name="objects"/> as the ones that are shown.</summary>
   internal MarkdownDialect WithObjects(ShownObjects objects) => this with { Objects = objects };

   ///<summary>Which code is shown as its visualization, such as the diagram that it describes, where a person writes. In a text that is only read, it says nothing: the view decides there.</summary>
   internal ShownVisualizations Visualizations { get; private init; } = ShownVisualizations.None;

   ///<summary>This dialect, with <paramref name="visualizations"/> as the ones that are shown.</summary>
   internal MarkdownDialect WithVisualizations(ShownVisualizations visualizations) => this with { Visualizations = visualizations };

   ///<summary>That of the text after the markdown in <paramref name="replaced"/> is replaced by as many chars as <paramref name="length"/> says: see <see cref="ShownObjects.AfterReplacing"/> and <see cref="ShownVisualizations.AfterReplacing"/>.</summary>
   internal MarkdownDialect AfterReplacing(SourceRange replaced, int length) => WithObjects(Objects.AfterReplacing(replaced, length)).WithVisualizations(Visualizations.AfterReplacing(replaced, length));

   ///<summary>This dialect, with no image or visualization of code shown, and no link drawn. The same is markup in it, whichever are.</summary>
   internal MarkdownDialect WithoutObjectsAndVisualizations => WithObjects(ShownObjects.None).WithVisualizations(ShownVisualizations.None);

   ///<summary>The dialect of markdown that a person puts in a text of this one, or takes out of it, read by itself: as they write it, with the same images loaded and the same links drawn.<br/>
   /// Front matter is only at the start of a whole text, and code is included only by a line of one.</summary>
   internal MarkdownDialect OfAPart => ForEditing.WithObjects(Objects with { Selected = null });

   internal bool IsForReading => _use == Use.Reading;

   bool IsMarkdown => _use != Use.ShowingPlainText;

   ///<summary>What a text is shown for.</summary>
   enum Use
   {
      Editing,
      Reading,
      ShowingPlainText
   }
}
