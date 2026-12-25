using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class by_tag
{
   static string InATagAfter(string startOfAComment, string endOfAComment = "") => $"a\n{startOfAComment}<b>{endOfAComment}\nc\n{startOfAComment}</b>{endOfAComment}\nd";

   [XFOnUIThread] public void is_the_code_between_the_tags() => ShownOf("#b", InATagAfter("// ")).Must().Be("c");
   [XFOnUIThread] public void finds_tags_in_comments_of_XML() => ShownOf("#b", InATagAfter("<!-- ", " -->")).Must().Be("c");
   [XFOnUIThread] public void finds_tags_in_comments_of_Python() => ShownOf("#b", InATagAfter("# ")).Must().Be("c");
   [XFOnUIThread] public void finds_tags_in_comments_of_SQL() => ShownOf("#b", InATagAfter("--")).Must().Be("c");
   [XFOnUIThread] public void finds_tags_in_comments_of_CSS() => ShownOf("#b", InATagAfter("/* ", " */")).Must().Be("c");
   [XFOnUIThread] public void finds_a_tag_that_starts_with_snippet_by_the_rest_of_its_name() => ShownOf("#One", "// <snippetOne>\na\n// </snippetOne>").Must().Be("a");
   [XFOnUIThread] public void takes_no_documentation_comment_for_a_tag() => ShownOf("#a", "#region a\n/// <summary>\n/// b\n/// </summary>\n#endregion").Must().Be("/// <summary>\n/// b\n/// </summary>");
}
