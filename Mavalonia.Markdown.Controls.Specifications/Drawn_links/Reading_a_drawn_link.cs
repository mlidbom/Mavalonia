using Avalonia;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

public class Reading_a_drawn_link
{
   const string Link = "[clean **up** books](chip:i)";
   const string Text = "clean up books";

   readonly DrawingApplication _application = new();
   readonly ViewInAWindow _view;

   public Reading_a_drawn_link() : this($"See {Link} first.") {}

   Reading_a_drawn_link(string markdown) => _view = new ViewInAWindow(markdown) { View = { DrawLink = _application.Draw } };

   string FrameOf(string markdown) => new ViewInAWindow(markdown) { View = { DrawLink = _application.Draw } }.Window.RenderFrame().Fingerprint;

   ViewInAWindow Rendered
   {
      get
      {
         _view.Window.RenderFrame();
         return _view;
      }
   }

   [XFOnUIThread] public void shows_it_as_wide_as_its_drawing() => Rendered.BoundsOf(Text).Width.Must().Be(ChipInOneColour.Width);
   [XFOnUIThread] public void shows_the_text_of_a_link_that_the_application_does_not_draw() => new ViewInAWindow("[a](b)") { View = { DrawLink = _application.Draw } }.BoundsOf("a").Width.Must().BeLessThan(20);
   [XFOnUIThread] public void shows_the_text_of_a_link_with_another_link_in_it() => new ViewInAWindow("[a <chip:l>](chip:i)") { View = { DrawLink = _application.Draw } }.BoundsOf("a").Width.Must().BeLessThan(20);
   [XFOnUIThread] public void whose_text_is_code_looks_as_any_other_does() => FrameOf("a [`b`](chip:i) c").Must().Be(FrameOf("a [b](chip:i) c"));
   [XFOnUIThread] public void whose_text_starts_with_a_space_in_a_task_looks_as_any_other_does() => FrameOf("- [ ] [ b](chip:i) c").Must().Be(FrameOf("- [ ] [b](chip:i) c"));
   [XFOnUIThread] public void is_seen() => new ViewInAWindow($"See {Link}, then\n\n## {Link}\n\n1. {Link}\n\n| A |\n|---|\n| b {Link} |") { View = { DrawLink = _application.Draw } }.Window.RenderFrame().SaveForInspectionAs("Drawn links in a view");
   [XFOnUIThread] public void leaves_the_plain_text_as_it_is() => Rendered.View.PlainText.Value.Must().Be($"See {Text} first.");
   [XFOnUIThread] public void leaves_the_displayed_text_as_it_is() => Rendered.View.DisplayedText.Must().Be($"See {Text} first.");
   [XFOnUIThread] public void tells_where_it_leads_when_it_is_clicked() => Rendered.Click(Text).ClickedLinks.Must().SequenceEqual(["chip:i"]);
   [XFOnUIThread] public void tells_where_it_leads_at_a_point() => Rendered.View.TargetOfTheLinkAt(_view.BoundsOf(Text).Center).Must().Be("chip:i");
   [XFOnUIThread] public void selects_all_of_it_with_two_clicks() => SelectedAfterTwoClicksAt(0.9).Must().Be(Link);
   [XFOnUIThread] public void selects_all_of_it_or_nothing_of_it_by_dragging() => (SelectedByDraggingFromTheStartTo(0.4), SelectedByDraggingFromTheStartTo(0.6)).Must().Be(("See ", $"See {Link}"));
   [XFOnUIThread] public async Task copies_its_text() => (await Rendered.Select("See", to: "first").Press(PhysicalKey.C, RawInputModifiers.Control).Window.Clipboard.TryGetTextAsync()).Must().Be($"See {Text} first");
   [XFOnUIThread] public void copies_its_markdown() => Rendered.Select("See", to: "first").View.SelectedMarkdown.Must().Be($"See {Link} first");

   [XFOnUIThread] public void draws_it_anew_when_the_application_says_so()
   {
      var before = _view.Window.RenderFrame().Fingerprint;
      _application.Colour = Brushes.Blue;
      _view.View.RedrawLinks();
      _view.Window.RenderFrame().Fingerprint.Must().NotBe(before);
   }

   [XFOnUIThread] public void shows_its_text_when_the_application_draws_it_no_more()
   {
      _application.NotDrawn.Add("chip:i");
      _view.View.RedrawLinks();
      _view.Window.RenderFrame().Fingerprint.Must().Be(new ViewInAWindow($"See {Link} first.").Window.RenderFrame().Fingerprint);
   }

   [XFOnUIThread] public void draws_those_of_markdown_that_is_set_anew()
   {
      _view.View.Markdown = "Then [a longer text](chip:j).";
      Rendered.BoundsOf("a longer text").Width.Must().Be(ChipInOneColour.Width);
   }

   [XFOnUIThread] public void draws_it_beside_a_diagram_and_code()
   {
      _view.View.Markdown = $"```\ncode\n```\n\n{Link} and `x`";
      Rendered.BoundsOf(Text).Width.Must().Be(ChipInOneColour.Width);
   }

   ///<summary>Such as Cloyt's, which labels a link with what it leads to is named now.</summary>
   public class that_the_application_labels_too : Reading_a_drawn_link
   {
      public that_the_application_labels_too() => _view.View.Links = [new TextLink(_view.View.PlainText.Links.Single().Range, "application") { Label = "tidy" }];

      [XFOnUIThread] public void draws_it() => Rendered.BoundsOf(Text).Width.Must().Be(ChipInOneColour.Width);
      [XFOnUIThread] public void asks_with_the_text_in_the_markdown() => _application.AskedFor.Select(it => it.Text).Must().SequenceEqual([Text]);
      [XFOnUIThread] public void copies_the_label_as_its_text() => Rendered.Select("See", to: "first").View.Shown!.SelectedText.Must().Be("See tidy first");
   }

   ///<summary>As one over text is, which would be hidden behind the drawing.</summary>
   [XFOnUIThread] public void shows_a_highlight_of_some_of_its_text_around_it()
   {
      var bounds = Rendered.PixelsOf(Text);
      var beside = new PixelRect(bounds.X - 2, bounds.Y + 5, 1, 6);
      var before = _view.Window.RenderFrame();
      _view.View.Highlights = [new TextHighlight(_view.RangeOf("up"), Brushes.Red)];
      _view.Window.RenderFrame().PixelsThatDifferFrom(before, beside).Sum().Must().Be(6);
   }

   Point PointInIt(double part) => _view.Window.PointOf(_view.View, new Point(_view.BoundsOf(Text).Left + part * ChipInOneColour.Width, _view.BoundsOf(Text).Center.Y));

   string SelectedAfterTwoClicksAt(double part)
   {
      var window = Rendered.Window;
      window.Click(PointInIt(part));
      window.Click(PointInIt(part));
      return _view.View.SelectedMarkdown;
   }

   string SelectedByDraggingFromTheStartTo(double part)
   {
      Rendered.Window.Drag(_view.StartOf("See"), PointInIt(part));
      return _view.View.SelectedMarkdown;
   }
}
