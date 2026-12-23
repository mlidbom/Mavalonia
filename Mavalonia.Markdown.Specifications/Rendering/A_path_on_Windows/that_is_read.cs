using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Rendering;
using Xunit;
using static Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows.ShownMarkdown;

namespace Mavalonia.Markdown.Specifications.Rendering.A_path_on_Windows;

public class that_is_read
{
   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_shown_as_it_is_written(string path) => Of(path).Must().Be(path);

   [Theory, MemberData(nameof(PathsOnWindows.WithABackslashBeforePunctuation), MemberType = typeof(PathsOnWindows))]
   public void is_shown_as_it_is_written_between_words(string path) => Of($"a {path} b").Must().Be($"a {path} b");

   [XF] public void has_a_source_for_each_character_that_is_that_character() =>
      Dialects.SelectMany(dialect => PathsOnWindows.WithABackslashBeforePunctuation.Select(it => it.Data).Select(path => (path, Text: RenderedMarkdown.Of($"> a {path}", dialect).Blocks.Single().Text)))
              .Where(it => !it.Text.Chars.Select(character => character.Source).SequenceEqual(Enumerable.Range(2, it.path.Length + 2).Select(offset => new SourceRange(offset, offset + 1))))
              .Select(it => it.path).Must().BeEmpty();

   [XF] public void is_not_escaped_where_nothing_is_markup() => RenderedMarkdown.Of(@"C:\\_a \_b", MarkdownDialect.PlainText).PlainText.Value.Must().Be(@"C:\\_a \_b");

   [XF] public void that_is_very_long_is_read_in_no_time() => Of(@"C:" + string.Concat(Enumerable.Repeat(@"\_a", 20_000))).Length.Must().Be(60_002);
}
