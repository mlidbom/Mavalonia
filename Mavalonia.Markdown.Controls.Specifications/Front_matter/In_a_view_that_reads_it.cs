using Avalonia.Input;
using Avalonia.Input.Platform;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Front_matter;

public class In_a_view_that_reads_it
{
   static readonly DataFormat<byte[]> HtmlFormat = DataFormat.CreateBytesPlatformFormat("HTML Format");

   static ViewInAWindow ViewOf(string markdown) => new(markdown) { View = { ReadsFrontMatter = true } };

   readonly ViewInAWindow _view = ViewOf(ASkill.Markdown);

   [XFOnUIThread] public void front_matter_is_a_block_of_YAML_code() => _view.BlockOf("name: a").Must().Satisfy(it => it is CodeBlock { Language: "yaml" });

   [XFOnUIThread] public async Task front_matter_is_drawn_as_a_block_of_YAML_code_is()
   {
      await ViewInAWindow.WorkOutTheColoursOf("name: drawn in a view", "yaml");
      ViewOf("---\nname: drawn in a view\n---\n\nd").IsDrawnAsIn(new ViewInAWindow("```yaml\nname: drawn in a view\n```\n\nd"), "name: drawn in a view").Must().BeTrue();
   }

   [XFOnUIThread] public void front_matter_is_copied_as_markdown_as_it_is_written()
   {
      _view.View.SelectAll();
      _view.View.SelectedMarkdown.Must().Be(ASkill.Markdown);
   }

   [XFOnUIThread] public async Task front_matter_is_copied_as_code_in_rich_text()
   {
      _view.View.SelectAll();
      await _view.View.Copy();
      CopiedHtml.ParseHtmlFormatOfWindows((await _view.Window.Clipboard.TryGetValueAsync(HtmlFormat))!).Markdown.Must().Be("```\nname: a\ndescription: b\n```\n\n# c\n\nd");
   }

   [XFOnUIThread] public void its_plain_text_is_that_of_the_markdown_rendered_for_reading_with_front_matter() =>
      _view.View.PlainText.Value.Must().Be(RenderedMarkdown.Of(ASkill.Markdown, MarkdownDialect.ForReading.WithFrontMatter).PlainText.Value);

   [XFOnUIThread] public void its_effective_dialect_is_that_for_reading_with_front_matter() => _view.View.EffectiveDialect.Must().Be(MarkdownDialect.ForReading.WithFrontMatter);

   [XFOnUIThread] public void its_effective_dialect_is_plain_text_where_the_dialect_is_plain_text()
   {
      _view.View.Dialect = MarkdownDialect.PlainText;
      _view.View.EffectiveDialect.Must().Be(MarkdownDialect.PlainText);
   }

   [XFOnUIThread] public void there_is_no_front_matter_where_the_dialect_is_plain_text()
   {
      _view.View.Dialect = MarkdownDialect.PlainText;
      _view.BlockOf("name: a").Must().Satisfy(it => it is Paragraph);
   }
}
