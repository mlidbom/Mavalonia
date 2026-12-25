using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>Such as in a log, or in Avalonia's developer tools.</summary>
public class A_dialect_as_text
{
   [XF] public void is_its_name() => MarkdownDialect.ForEditing.ToString().Must().Be("ForEditing");
   [XF] public void tells_what_else_it_reads() => MarkdownDialect.ForReading.WithFrontMatter.WithIncludedCode.ToString().Must().Be("ForReading.WithFrontMatter.WithIncludedCode");
   [XF] public void of_plain_text_is_its_name_whatever_it_is_to_read() => MarkdownDialect.PlainText.WithFrontMatter.WithIncludedCode.ToString().Must().Be("PlainText");
}
