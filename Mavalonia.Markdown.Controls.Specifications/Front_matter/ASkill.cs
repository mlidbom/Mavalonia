namespace Mavalonia.Markdown.Controls.Specifications.Front_matter;

///<summary>The markdown of a skill, which starts with front matter.</summary>
static class ASkill
{
   internal const string Markdown = "---\nname: a\ndescription: b\n---\n\n# c\n\nd";

   ///<summary>The blocks that an editor shows of <see cref="Markdown"/> where front matter isn't read.</summary>
   internal static readonly IReadOnlyList<string> BlocksInAnEditorWithoutFrontMatter = ["break \"\"", "paragraph \"name: a\ndescription: b\n---\"", "heading 1 \"c\"", "paragraph \"d\""];
}
