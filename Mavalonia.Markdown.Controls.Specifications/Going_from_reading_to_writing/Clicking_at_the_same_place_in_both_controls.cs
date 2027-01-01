using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Drawn_links;
using Mavalonia.Markdown.Controls.Specifications.Front_matter;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

///<summary>Wherever a person clicks, <see cref="MarkdownView.GetOffsetAt"/> returns the offset that the caret of a <see cref="MarkdownEditor"/> is at after a click there.</summary>
public class Clicking_at_the_same_place_in_both_controls
{
   static IReadOnlyList<BothControls.Difference> DifferencesIn(string markdown) => new BothControls(markdown).FindDifferences();

   [XFOnUIThread] public void with_nothing_in_them() => DifferencesIn("").Must().BeEmpty();
   [XFOnUIThread] public void with_a_paragraph_that_wraps() => DifferencesIn("Some words that wrap at the end of a line, as there are so many of them that they have no room on two.").Must().BeEmpty();
   [XFOnUIThread] public void with_paragraphs_and_line_breaks() => DifferencesIn("One\ntwo\n\nthree\n\n\nfour  \nfive").Must().BeEmpty();
   [XFOnUIThread] public void with_empty_paragraphs_between_others() => DifferencesIn("a\n\n\n\nb").Must().BeEmpty();
   [XFOnUIThread] public void with_formatted_words() => DifferencesIn("**a b** c *d* ~~e~~ `f` **g *h* i** [j k](l) ***m***").Must().BeEmpty();
   [XFOnUIThread] public void with_escaped_characters_and_entities() => DifferencesIn(@"a \* b &amp; c 😀 d").Must().BeEmpty();
   [XFOnUIThread] public void with_headings() => DifferencesIn("# One\n\ntwo\n\n## **Three** four\n\n### Five ###").Must().BeEmpty();
   [XFOnUIThread] public void with_lists() => DifferencesIn("- a\n- b\n  - c\n\n    d\n- e\n\n1. f\n2. g").Must().BeEmpty();
   [XFOnUIThread] public void with_tasks_but_for_their_boxes() => DifferencesIn("- [ ] a\n- [x] **b**\n- [ ] ").Must().BeEmpty();
   [XFOnUIThread] public void with_boxes_that_are_written_as_characters_and_are_no_tasks() => DifferencesIn("&#9744; a\n\n# &#9745; b\n\n- ☐ c").Must().BeEmpty();
   [XFOnUIThread] public void with_quotes() => DifferencesIn("> a\n> b\n>\n> > c\n\nd").Must().BeEmpty();
   [XFOnUIThread] public void with_a_table() => DifferencesIn("| A | B c |\n|---|--:|\n| d | **e** |\n|  | f |").Must().BeEmpty();
   [XFOnUIThread] public void with_a_line_across_the_page() => DifferencesIn("a\n\n---\n\nb").Must().BeEmpty();
   [XFOnUIThread] public void with_code() => DifferencesIn("```csharp\nvar x = 1;\n\nvar y = 2;\n```").Must().BeEmpty();
   [XFOnUIThread] public void with_the_line_breaks_of_Windows() => DifferencesIn("a **b**\r\nc\r\n\r\n- d\r\n- e").Must().BeEmpty();

   [XFOnUIThread] public void with_front_matter_that_both_read() =>
      new BothControls(ASkill.Markdown, (view, editor) => view.ReadsFrontMatter = editor.ReadsFrontMatter = true).FindDifferences().Must().BeEmpty();

   [XFOnUIThread] public void with_links_that_the_application_draws() =>
      new BothControls("a [b c](chip:d) e", (view, editor) => view.DrawLink = editor.DrawLink = new DrawingApplication().Draw).FindDifferences().Must().BeEmpty();

   [XFOnUIThread] public void with_an_image_that_both_have_loaded() =>
      new BothControls("a ![b c](d.png) e", (view, editor) => view.LoadImage = editor.LoadImage = EditorWithImages.LoadUnlessMissing).FindDifferences().Must().BeEmpty();
}
