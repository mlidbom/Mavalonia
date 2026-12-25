using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class written_in_other_ways
{
   [XFOnUIThread] public void without_a_language() => ShownBy("[!code[](f.cs)]", "a").Must().Be("a");
   [XFOnUIThread] public void with_a_description_in_the_brackets() => ShownBy("[!code-csharp[Main](f.cs)]", "a").Must().Be("a");
   [XFOnUIThread] public void with_a_title() => ShownBy("""[!code-csharp[](f.cs#L1 "b (c)")]""", "a").Must().Be("a");
   [XFOnUIThread] public void with_capital_letters() => ShownBy("[!CODE-csharp[](f.cs)]", "a").Must().Be("a");
   [XFOnUIThread] public void with_spaces_after_it() => ShownBy("[!code-csharp[](f.cs)]  ", "a").Must().Be("a");
}
