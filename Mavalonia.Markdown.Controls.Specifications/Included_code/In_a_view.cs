using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code;

public class In_a_view
{
   static readonly DataFormat<byte[]> HtmlFormat = DataFormat.CreateBytesPlatformFormat("HTML Format");

   static ViewInAWindow Show(string markdown, CodeFilesInMemory? files = null)
   {
      var view = new ViewInAWindow(markdown) { View = { CodeFiles = files ?? ACodeFile.InMemory } };
      view.Window.RenderFrame();
      return view;
   }

   public class without_code_files : In_a_view
   {
      readonly ViewInAWindow _view = new($"a\n\n{ACodeFile.InclusionOfTheRegion}");

      [XFOnUIThread] public void the_line_is_text_as_any_other() => _view.BlockOf("order").Must().Satisfy(it => it is Paragraph);

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_line_leads_nowhere() => _view.ClickWithCtrl("order").ClickedLinks.Must().BeEmpty();
   }

   public class with_a_line_between_paragraphs : In_a_view
   {
      readonly CodeFilesInMemory _files = ACodeFile.InMemory;
      readonly ViewInAWindow _view;

      public with_a_line_between_paragraphs() => _view = Show($"before\n\n{ACodeFile.InclusionOfTheRegion}\n\nafter", _files);

      [XFOnUIThread] public void the_code_is_displayed_in_place_of_the_line() => _view.View.DisplayedText.Must().Be($"before\n{ACodeFile.Region}\nafter");

      [XFOnUIThread] public async Task the_code_is_drawn_as_a_block_of_code_is()
      {
         await ViewInAWindow.WorkOutTheColoursOf(ACodeFile.Region, "csharp");
         _view.Window.RenderFrame().Fingerprint.Must().Be(new ViewInAWindow($"before\n\n```csharp\n{ACodeFile.Region}\n```\n\nafter").Window.RenderFrame().Fingerprint);
      }

      [XFOnUIThread] public void its_plain_text_is_that_of_the_markdown_rendered_in_its_effective_dialect() =>
         _view.View.PlainText.Value.Must().Be(RenderedMarkdown.Of(_view.View.Markdown, _view.View.EffectiveDialect).PlainText.Value);

      [XFOnUIThread] public void its_plain_text_has_the_line() => _view.View.PlainText.Value.Must().Be($"before\n{ACodeFile.InclusionOfTheRegion}\nafter");

      [XFOnUIThread] public void text_after_the_code_is_where_it_is_seen() => _view.BoundsOf("after").Top.Must().BeGreaterThan(_view.BoundsOfEach(ACodeFile.InclusionOfTheRegion)[0].Bottom + 40);

      [XFOnUIThread] public void a_link_of_the_application_after_the_code_is_clicked_where_it_is_seen()
      {
         _view.View.Links = [new TextLink(_view.RangeOf("after"), "x")];
         _view.Click("after").ClickedLinks.Must().SequenceEqual(["x"]);
      }

      [XFOnUIThread] public async Task a_link_and_a_highlight_of_the_application_over_a_part_of_the_line_are_not_drawn()
      {
         await ViewInAWindow.WorkOutTheColoursOf(ACodeFile.Region, "csharp");
         var without = _view.Window.RenderFrame().Fingerprint;
         _view.View.Links = [new TextLink(_view.RangeOf("shop.cs"), "x")];
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("shop.cs"), Brushes.Yellow)];
         _view.Window.RenderFrame().Fingerprint.Must().Be(without);
      }

      [XFOnUIThread] public void a_label_of_a_link_before_the_code_leaves_the_code_as_it_is()
      {
         _view.View.Links = [new TextLink(_view.RangeOf("before"), "x") { Label = "a longer label" }];
         _view.View.DisplayedText.Must().Be($"a longer label\n{ACodeFile.Region}\nafter");
      }

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_code_leads_to_its_lines_in_the_file() => _view.ClickWithCtrl(ACodeFile.InclusionOfTheRegion).ClickedLinks.Must().SequenceEqual(["shop.cs#L4-L7"]);
      [XFOnUIThread] public void a_click_alone_on_the_code_leads_nowhere() => _view.Click(ACodeFile.InclusionOfTheRegion).ClickedLinks.Must().BeEmpty();

      public class that_is_all_selected : with_a_line_between_paragraphs
      {
         public that_is_all_selected() => _view.View.SelectAll();

         [XFOnUIThread] public void the_line_is_copied_as_markdown() => _view.View.SelectedMarkdown.Must().Be(_view.View.Markdown);

         [XFOnUIThread] public async Task the_code_is_copied_as_text()
         {
            await _view.View.Copy();
            (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be($"before\n\n{ACodeFile.Region}\n\nafter");
         }

         [XFOnUIThread] public async Task the_code_is_copied_as_code_in_rich_text()
         {
            await _view.View.Copy();
            CopiedHtml.ParseHtmlFormatOfWindows((await _view.Window.Clipboard.TryGetValueAsync(HtmlFormat))!).Markdown.Must().Be($"before\n\n```csharp\n{ACodeFile.Region}\n```\n\nafter");
         }
      }

      public class after_the_file_has_changed : with_a_line_between_paragraphs
      {
         public after_the_file_has_changed()
         {
            _files[ACodeFile.Path] = "\n#region order\nnew\n#endregion";
            _view.Window.RenderFrame();
         }

         [XFOnUIThread] public void the_new_code_is_displayed() => _view.View.DisplayedText.Must().Be("before\nnew\nafter");
         [XFOnUIThread] public void a_click_with_Ctrl_leads_to_the_new_lines() => _view.ClickWithCtrl(ACodeFile.InclusionOfTheRegion).ClickedLinks.Must().SequenceEqual(["shop.cs#L3-L3"]);
      }

      public class that_is_no_longer_in_a_window : with_a_line_between_paragraphs
      {
         public that_is_no_longer_in_a_window() => _view.Window.Content = new MarkdownView();

         [XFOnUIThread] public void does_not_follow_the_files_which_would_keep_it_alive() => _files.AreFollowed.Must().BeFalse();

         [XFOnUIThread] public void displays_what_the_file_has_become_once_it_is_in_a_window_again()
         {
            _files[ACodeFile.Path] = "#region order\nnew\n#endregion";
            _view.Window.Content = _view.ScrollViewer;
            _view.Window.RenderFrame();
            _view.View.DisplayedText.Must().Be("before\nnew\nafter");
         }
      }

      public class whose_application_stops_including_code : with_a_line_between_paragraphs
      {
         public whose_application_stops_including_code() => _view.View.CodeFiles = null;

         [XFOnUIThread] public void displays_the_line() => _view.View.DisplayedText.Must().Be($"before\n{ACodeFile.InclusionOfTheRegion}\nafter");
         [XFOnUIThread] public void does_not_follow_the_files() => _files.AreFollowed.Must().BeFalse();
      }
   }

   public class with_other_blocks_around_the_line : In_a_view
   {
      static IReadOnlyList<string> DisplayedLinesOf(string markdown) => Show(markdown).View.DisplayedText.Split('\n');

      [XFOnUIThread] public void code_right_after_a_line_of_text_is_a_block_of_its_own() => DisplayedLinesOf($"a\n{ACodeFile.InclusionOfTheRegion}\nb").Must().SequenceEqual(["a", ..ACodeFile.Region.Split('\n'), "b"]);
      [XFOnUIThread] public void code_in_a_quote_is_displayed() => DisplayedLinesOf($"> a\n>\n> {ACodeFile.InclusionOfTheRegion}").Must().SequenceEqual(["a", ..ACodeFile.Region.Split('\n')]);
      [XFOnUIThread] public void code_in_a_list_item_is_displayed() => DisplayedLinesOf($"- a\n\n  {ACodeFile.InclusionOfTheRegion}\n- b").Must().SequenceEqual(["a", ..ACodeFile.Region.Split('\n'), "b"]);
      [XFOnUIThread] public void code_that_is_included_twice_is_displayed_twice() => DisplayedLinesOf($"{ACodeFile.InclusionOfTheRegion}\n\n{ACodeFile.InclusionOfTheRegion}").Must().SequenceEqual([..ACodeFile.Region.Split('\n'), ..ACodeFile.Region.Split('\n')]);
   }

   [XFOnUIThread] public void why_there_is_no_code_is_drawn_faintly()
   {
      var view = Show("[!code-csharp[](missing.cs)]");
      var frame = view.Window.RenderFrame().Fingerprint;
      view.View.FaintForeground = Brushes.Orange;
      view.Window.RenderFrame().Fingerprint.Must().NotBe(frame);
   }

   [XFOnUIThread] public void it_is_seen() => Show($"The text before it.\n\n{ACodeFile.InclusionOfTheRegion}\n\n- An item\n\n  {ACodeFile.InclusionOfTheRegion}\n\n[!code-csharp[](shop.cs#payment)]\n\n[!code-csharp[](missing.cs)]").Window.RenderFrame().SaveForInspectionAs("Included code in a view");
}
