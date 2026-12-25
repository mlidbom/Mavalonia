using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes.LineThatIncludesCode;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

public class written_wrong
{
   static void IsTextAsAnyOther(string line) => ShownBy(line, "a").Must().Be(line);

   [XFOnUIThread] public void with_text_after_it() => IsTextAsAnyOther("[!code-csharp[](f.cs)] b");
   [XFOnUIThread] public void without_a_path() => IsTextAsAnyOther("[!code-csharp[]()]");
   [XFOnUIThread] public void without_its_last_bracket() => IsTextAsAnyOther("[!code-csharp[](f.cs)");
   [XFOnUIThread] public void in_code() => ShownBy("```\n[!code-csharp[](f.cs)]\n```", "a").Must().Be("[!code-csharp[](f.cs)]");
}
