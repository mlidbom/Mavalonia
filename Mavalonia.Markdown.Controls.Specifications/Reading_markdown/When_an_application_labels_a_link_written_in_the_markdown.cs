using Avalonia;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

///<summary>
/// A <see cref="TextLink.Label"/> over a link written in the markdown, such as Cloyt's <c>[@name](aigent:id)</c> labelled with what the aigent is named now.
/// The application finds the link in <see cref="PlainText.Links"/>.
///</summary>
public class When_an_application_labels_a_link_written_in_the_markdown
{
   const string Link = "[@old-name](aigent:1)";
   const string Label = "@new-name";

   readonly ViewInAWindow _view;

   When_an_application_labels_a_link_written_in_the_markdown(string markdown, Func<ViewInAWindow, PlainTextRange> labelled)
   {
      _view = new ViewInAWindow(markdown);
      _view.View.Links = [new TextLink(labelled(_view), "application") { Label = Label }];
   }

   static PlainTextRange TheWholeLink(ViewInAWindow view) => view.View.PlainText.Links.Single().Range;

   static string FrameOf(ViewInAWindow view) => view.Window.RenderFrame().Fingerprint;

   public class over_the_whole_of_its_text() : When_an_application_labels_a_link_written_in_the_markdown($"Ask {Link} about it.", TheWholeLink)
   {
      const string WrittenWithTheLabel = $"Ask [{Label}](aigent:1) about it.";
      static readonly DataFormat<byte[]> HtmlFormat = DataFormat.CreateBytesPlatformFormat("HTML Format");

      [XFOnUIThread] public void the_view_displays_the_label_in_place_of_its_text() => _view.View.DisplayedText.Must().Be($"Ask {Label} about it.");
      [XFOnUIThread] public void it_looks_as_the_link_written_with_the_label_as_its_text_does() => FrameOf(_view).Must().Be(FrameOf(new ViewInAWindow(WrittenWithTheLabel)));
      [XFOnUIThread] public void its_text_is_where_the_label_is_shown() => _view.View.BoundsOf(TheWholeLink(_view)).Must().SequenceEqual([new ViewInAWindow(WrittenWithTheLabel).BoundsOf(Label)]);
      [XFOnUIThread] public void a_click_on_the_label_tells_the_target_written_in_the_markdown() => _view.Click("@old-name").ClickedLinks.Must().SequenceEqual(["aigent:1"]);
      [XFOnUIThread] public void the_menu_copies_the_target_written_in_the_markdown_from_the_label() => _view.View.TargetOfTheLinkAt(_view.BoundsOf("@old-name").Center).Must().Be("aigent:1");
      [XFOnUIThread] public void selecting_the_label_selects_the_link_as_it_is_written() => _view.Select("@old-name", to: "@old-name").View.SelectedMarkdown.Must().Be(Link);
      [XFOnUIThread] public void selecting_across_the_label_selects_the_link_as_it_is_written() => _view.Select("Ask", to: "about").View.SelectedMarkdown.Must().Be($"Ask {Link} about");

      [XFOnUIThread] public void selecting_from_before_the_label_to_anywhere_within_it_selects_all_of_the_link_or_none_of_it() =>
         SelectedFromTheStartTo([_view.StartOf("@old-name"), _view.CenterOf("@old-name"), _view.EndOf("@old-name")]).Must().Satisfy(it => it.All(selected => selected == "Ask " || selected == $"Ask {Link}"));

      [XFOnUIThread] public async Task copying_the_label_with_Ctrl_and_C_copies_it_as_text() =>
         (await CopiedFrom(_view.Select("@old-name", to: "@old-name")).TryGetTextAsync()).Must().Be(Label);

      [XFOnUIThread] public async Task copying_the_label_with_Ctrl_and_Shift_and_C_copies_the_link_as_it_is_written() =>
         (await _view.Select("@old-name", to: "@old-name").Press(PhysicalKey.C, RawInputModifiers.Control | RawInputModifiers.Shift).Window.Clipboard.TryGetTextAsync()).Must().Be(Link);

      [XFOnUIThread] public async Task copying_the_label_with_Ctrl_and_C_copies_rich_text_of_the_link_as_it_is_written() =>
         CopiedHtml.ParseHtmlFormatOfWindows((await CopiedFrom(_view.Select("@old-name", to: "@old-name")).TryGetValueAsync(HtmlFormat))!).Markdown.Must().Be(Link);

      [XFOnUIThread] public void a_highlight_over_its_text_looks_as_one_over_the_link_written_with_the_label_as_its_text_does()
      {
         _view.View.Highlights = [new TextHighlight(TheWholeLink(_view), Brushes.Yellow)];
         var written = new ViewInAWindow(WrittenWithTheLabel);
         written.View.Highlights = [new TextHighlight(written.RangeOf(Label), Brushes.Yellow)];
         FrameOf(_view).Must().Be(FrameOf(written));
      }

      ///<summary>What is selected by dragging from the start of the text to each of <paramref name="points"/>.</summary>
      IReadOnlyList<string> SelectedFromTheStartTo(IReadOnlyList<Point> points) =>
         [..points.Select(it =>
         {
            _view.Window.Drag(_view.StartOf("Ask"), it);
            return _view.View.SelectedMarkdown;
         })];

      static IClipboard CopiedFrom(ViewInAWindow view) => view.Press(PhysicalKey.C, RawInputModifiers.Control).Window.Clipboard;
   }

   ///<summary>The label is formatted as the first char of the link's text is, as each label is.</summary>
   public class over_the_whole_of_its_text_that_is_all_bold() : When_an_application_labels_a_link_written_in_the_markdown("Ask [**@old-name**](aigent:1).", TheWholeLink)
   {
      [XFOnUIThread] public void it_looks_as_the_link_written_all_bold_with_the_label_as_its_text_does() => FrameOf(_view).Must().Be(FrameOf(new ViewInAWindow($"Ask [**{Label}**](aigent:1).")));
   }

   ///<summary>The label is formatted as the first char of the link's text is, as each label is.</summary>
   public class over_the_whole_of_its_text_that_is_bold_after_its_first_char() : When_an_application_labels_a_link_written_in_the_markdown("Ask [@**old**-name](aigent:1).", TheWholeLink)
   {
      [XFOnUIThread] public void it_looks_as_the_link_written_with_the_label_as_its_text_and_not_bold_does() => FrameOf(_view).Must().Be(FrameOf(new ViewInAWindow($"Ask [{Label}](aigent:1).")));
      [XFOnUIThread] public void selecting_the_label_selects_the_link_as_it_is_written() => _view.Select("@old-name", to: "@old-name").View.SelectedMarkdown.Must().Be("[@**old**-name](aigent:1)");
   }

   public class over_a_part_of_its_text() : When_an_application_labels_a_link_written_in_the_markdown($"Ask {Link}.", view => view.RangeOf("old"))
   {
      [XFOnUIThread] public void the_view_displays_its_text_as_it_is() => _view.View.DisplayedText.Must().Be("Ask @old-name.");
   }

   public class over_its_text_and_more() : When_an_application_labels_a_link_written_in_the_markdown($"Ask {Link}.", view => view.RangeOf("@old-name."))
   {
      [XFOnUIThread] public void the_view_displays_its_text_as_it_is() => _view.View.DisplayedText.Must().Be("Ask @old-name.");
   }

   public class around_an_image() : When_an_application_labels_a_link_written_in_the_markdown("Ask [![a picture](picture.png)](aigent:1).", TheWholeLink)
   {
      [XFOnUIThread] public void the_view_displays_the_description_of_the_image_as_it_is() => _view.View.DisplayedText.Must().Be("Ask a picture.");
   }

   public class over_the_whole_of_its_text_when_another_link_of_the_application_overlaps_it : When_an_application_labels_a_link_written_in_the_markdown
   {
      public over_the_whole_of_its_text_when_another_link_of_the_application_overlaps_it() : base($"Ask {Link}.", TheWholeLink) =>
         _view.View.Links = [.._view.View.Links, new TextLink(_view.RangeOf("old"), "other")];

      [XFOnUIThread] public void the_view_displays_its_text_as_it_is() => _view.View.DisplayedText.Must().Be("Ask @old-name.");
   }
}
