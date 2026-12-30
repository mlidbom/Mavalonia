using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

public class A_link_that_is_drawn
{
   const string Link = "[b c d e f g](chip:i)";

   [XFOnUIThread] public void is_as_wide_as_its_drawing() => new EditorWithDrawnLinks($"a {Link} h‸").BoundsOf(Link).Width.Must().Be(ChipInOneColour.Width);
   [XFOnUIThread] public void that_is_no_higher_than_text_leaves_its_line_as_high_as_it_is() => new EditorWithDrawnLinks($"a {Link} h‸").BoundsOf(Link).Height.Must().Be(new EditorWithDrawnLinks("a b h‸").BoundsOf("b").Height);
   [XFOnUIThread] public void that_there_is_no_room_for_on_the_line_is_as_a_whole_on_the_next() => new EditorWithDrawnLinks($"{string.Join(' ', Enumerable.Repeat("word", 20))} {Link}‸").BoundsOf(Link).Must().Satisfy(it => it.Left < 20 && it.Top > 20);
   [XFOnUIThread] public void is_seen() => new EditorWithDrawnLinks($"a {Link} h\n\n# {Link}\n\n- {Link}\n- [ ] i\n\n| A | B |\n|---|---|\n| {Link} f | ⟦g {Link} h⟧ |").Window.RenderFrame().SaveForInspectionAs("Drawn links in the editor");

   public class and_would_be_wider_than_there_is_room_for : A_link_that_is_drawn
   {
      static double WidthMeasuredFor(EditorWithDrawnLinks editor)
      {
         editor.Window.RenderFrame();
         return editor.Application.Drawings.Single().Value.AvailableWidths[^1];
      }

      [XFOnUIThread] public void is_told_how_much_there_is() => WidthMeasuredFor(new EditorWithDrawnLinks("[b](chip:wide)‸")).Must().Be(780.0);
      [XFOnUIThread] public void is_told_how_much_there_is_in_a_list() => WidthMeasuredFor(new EditorWithDrawnLinks("- [b](chip:wide)‸")).Must().Satisfy(it => it is > 700 and < 780);
      [XFOnUIThread] public void is_told_how_much_there_is_in_a_line_of_the_greatest_length() => WidthMeasuredFor(new EditorWithDrawnLinks("[b](chip:wide)‸") { Editor = { MaxLineLength = 40 } }).Must().BeLessThan(500);
      [XFOnUIThread] public void is_as_wide_as_that() => new EditorWithDrawnLinks("a [b](chip:wide) c‸").BoundsOf("[b](chip:wide)").Width.Must().Be(780.0);
   }

   public class and_is_clicked : A_link_that_is_drawn
   {
      readonly EditorWithDrawnLinks _editor = new($"a {Link} h‸");

      EditorWithDrawnLinks Click(bool onTheRight = false, int times = 1, RawInputModifiers modifiers = RawInputModifiers.None)
      {
         var bounds = _editor.BoundsOf(Link);
         for(var time = 0; time < times; time++) _editor.Window.Click(new Point(onTheRight ? bounds.Right - 5 : bounds.Left + 5, bounds.Center.Y), modifiers);
         return _editor;
      }

      [XFOnUIThread] public void on_its_left_puts_the_caret_before_it() => Click().Markdown.Must().Be($"a ‸{Link} h");
      [XFOnUIThread] public void on_its_right_puts_the_caret_after_it() => Click(onTheRight: true).Markdown.Must().Be($"a {Link}‸ h");
      [XFOnUIThread] public void tells_the_application_where_it_leads() => Click().InAWindow.ClickedLinks.Must().SequenceEqual(["chip:i"]);
      [XFOnUIThread] public void tells_that_Ctrl_is_pressed() => Click(modifiers: RawInputModifiers.Control).InAWindow.LinkClicks.Single().KeyModifiers.Must().Be(KeyModifiers.Control);
      [XFOnUIThread] public void twice_selects_it() => Click(onTheRight: true, times: 2).Markdown.Must().Be($"a ⟦{Link}⟧ h");
   }

   public class and_selected : A_link_that_is_drawn
   {
      [XFOnUIThread] public void looks_otherwise_all_over_than_when_it_is_not()
      {
         var area = new PixelRect(12, 14, 56, 10);
         new EditorWithDrawnLinks("⟦[b](chip:i)⟧ d").Window.RenderFrame().PixelsThatDifferFrom(new EditorWithDrawnLinks("[b](chip:i) d‸").Window.RenderFrame(), area).Sum().Must().Be(56 * 10);
      }

      static RenderedEditor EditorOf(string markdown) => new EditorWithDrawnLinks(markdown).InAWindow.RenderedView.Editor!;

      [XFOnUIThread] public void is_copied_as_its_text() => EditorOf("⟦a [b c](chip:i) e⟧").SelectedText.Must().Be("a b c e");
      [XFOnUIThread] public void is_copied_as_its_markdown() => EditorOf("x ⟦a [**b** c](chip:i) e⟧ y").SelectedMarkdown.Must().Be("a [**b** c](chip:i) e");
      [XFOnUIThread] public void is_copied_as_its_markdown_with_the_definition_of_its_address() => EditorOf("x ⟦[a][b]⟧ y\n\n[b]: chip:i").SelectedMarkdown.Must().Be("[a][b]\n\n[b]: chip:i");
      [XFOnUIThread] public void is_copied_as_a_link_in_HTML() => EditorOf("⟦[b c](chip:i)⟧ e").SelectedHtml.Must().Contain("<a href=\"chip:i\">b c</a>");
   }

   ///<summary>Such as for a tooltip of the application.</summary>
   public class tells_where_it_leads_to_an_application_that_asks_for_the_link_at_a_point : A_link_that_is_drawn
   {
      readonly EditorWithDrawnLinks _editor = new($"a {Link} [i](j) k‸") { Editor = { Margin = new Thickness(30, 20) } };

      string? TargetAt(string markdown) => _editor.Editor.TargetOfTheLinkAt(_editor.Window.PointIn(_editor.Editor, _editor.BoundsOf(markdown).Center));

      [XFOnUIThread] public void in_the_rendered_view() => TargetAt(Link).Must().Be("chip:i");
      [XFOnUIThread] public void as_does_a_link_that_is_not_drawn() => TargetAt("[i](j)").Must().Be("j");
      [XFOnUIThread] public void as_other_text_does_not() => TargetAt("k").Must().BeNull();

      [XFOnUIThread] public void in_the_source_view()
      {
         _editor.Editor.ShowsSource = true;
         new[] { TargetAt(Link), TargetAt("k") }.Must().SequenceEqual(["chip:i", null]);
      }
   }
}
