using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>The application decides which links are drawn. The others are shown as their text.</summary>
public class Which_links_are_drawn
{
   static string Shown(string markdown) => new EditorWithDrawnLinks(markdown).Shown;

   [XFOnUIThread] public void are_none_unless_the_application_draws_any() => new EditorInAWindow("a [b](chip:i)‸").Shown.Must().Be("a b");
   [XFOnUIThread] public void are_those_that_the_application_draws() => Shown("a [b](chip:i) [c](https://d.e)‸").Must().Be("a ▣ c");
   [XFOnUIThread] public void are_those_whose_address_is_elsewhere_too() => Shown("a [b][c]\n\n[c]: chip:i‸").Must().Satisfy(it => it.StartsWith("a ▣\n", StringComparison.Ordinal));
   [XFOnUIThread] public void are_those_in_any_text() => Shown("‸# [a](chip:i)\n\n- [b](chip:i)\n- [ ] [c](chip:i)\n\n> [d](chip:i)\n\n| [e](chip:i) |\n|---|").Must().Be("▣\n▣\n▣\n▣\n▣");
   [XFOnUIThread] public void are_none_in_code() => Shown("`[a](chip:i)`‸").Must().Be("[a](chip:i)");
   [XFOnUIThread] public void are_none_with_an_image_in_their_text() => Shown("[a ![b](c.png)](chip:i)‸").Must().Be("a ![b](c.png)");
   [XFOnUIThread] public void are_none_with_another_link_in_their_text() => Shown("[a <chip:l> b](chip:i)‸").Must().Be("a ▣ b");
   [XFOnUIThread] public void are_none_without_text() => Shown("a [](chip:i)‸").Must().Be("a [](chip:i)");
   [XFOnUIThread] public void are_those_with_formats_in_their_text() => Shown("a [**b** `c`](chip:i)‸").Must().Be("a ▣");

   public class is_asked : Which_links_are_drawn
   {
      static IReadOnlyList<LinkToDraw> AskedFor(string markdown) => new EditorWithDrawnLinks(markdown).Application.AskedFor;

      [XFOnUIThread] public void with_where_the_link_leads_and_its_text_without_markup() => AskedFor("[a **b**\nc](chip:i)‸").Select(it => (it.Target, it.Text)).Must().SequenceEqual([("chip:i", "a b c")]);
      [XFOnUIThread] public void once_for_the_same_link_in_several_places() => AskedFor("[a](chip:i) [a](chip:i)\n\n- [a](chip:i)‸").Must().HaveCount(1);
      [XFOnUIThread] public void with_the_font_size_of_the_text_that_the_link_is_in() => AskedFor("# [a](chip:i)\n\n[a](chip:i)‸").Must().Satisfy(it => it.Count == 2 && it[0].FontSize > it[1].FontSize * 1.4);

      [XFOnUIThread] public void with_the_font_size_that_there_is_now()
      {
         var editor = new EditorWithDrawnLinks("[a](chip:i)‸");
         editor.Editor.FontSize = 31;
         editor.Application.AskedFor[^1].FontSize.Must().Be(31.0);
      }

      [XFOnUIThread] public void nothing_while_the_view_is_in_no_window()
      {
         var application = new DrawingApplication();
         var view = new MarkdownView { Markdown = "[a](chip:i)", DrawLink = application.Draw };
         application.AskedFor.Must().BeEmpty();
         _ = new HeadlessWindow(view);
         application.AskedFor.Must().HaveCount(1);
      }
   }

   ///<summary>Whether a link is drawn has to be the same wherever it is, as an edit can move it.</summary>
   [XFOnUIThread] public void are_none_to_what_the_application_draws_only_some_links_to()
   {
      var editor = new EditorInAWindow("# [a](chip:i)\n\n[a](chip:i) [b](chip:j)‸") { Editor = { DrawLink = link => link is { Target: "chip:i", FontSize: < 20 } ? null : new ChipInOneColour(Brushes.Orange) } };
      editor.Window.RenderFrame();
      editor.RenderedView.DrawnLinks.Must().SequenceEqual(["chip:j"]);
   }

   public class are_others : Which_links_are_drawn
   {
      readonly EditorWithDrawnLinks _editor = new("a [b](chip:i) [c](chip:j)‸");

      [XFOnUIThread] public void when_the_application_draws_one_no_more() => _editor.Draw("chip:i", draws: false).Shown.Must().Be("a b ▣");
      [XFOnUIThread] public void when_the_application_draws_one_again() => _editor.Draw("chip:i", draws: false).Draw("chip:i").Shown.Must().Be("a ▣ ▣");

      [XFOnUIThread] public void when_the_application_draws_none_any_more()
      {
         _editor.Editor.DrawLink = null;
         _editor.Shown.Must().Be("a b c");
      }

      [XFOnUIThread] public void to_those_of_another_document()
      {
         _editor.Editor.Document = new TextDocument("d [e](chip:k)");
         _editor.Shown.Must().Be("d ▣");
      }

      [XFOnUIThread] public void not_when_the_document_is_edited_by_others()
      {
         _editor.Editor.Document.Insert(0, "[x](chip:x) ");
         _editor.Shown.Must().Be("▣ a ▣ ▣");
      }
   }

   ///<summary>As <see cref="MarkdownEditor.EffectiveDialect"/> promises.</summary>
   [XFOnUIThread] public void are_the_same_to_an_application_that_reads_the_text_by_itself() => new EditorWithDrawnLinks("a [b](chip:i) [c](d)‸").ReadByTheApplication.Must().Be("a ▣ c");

   public class and_how : Which_links_are_drawn
   {
      readonly EditorWithDrawnLinks _editor = new("a [b](chip:i)‸");
      readonly string _before;

      public and_how() => _before = _editor.Window.RenderFrame().Fingerprint;

      string Frame => _editor.Window.RenderFrame().Fingerprint;

      [XFOnUIThread] public void stays_when_the_application_would_draw_them_otherwise_but_does_not_say_so()
      {
         _editor.Application.Colour = Brushes.Blue;
         _editor.Editor.InvalidateVisual();
         Frame.Must().Be(_before);
      }

      [XFOnUIThread] public void changes_when_the_application_has_them_drawn_anew()
      {
         _editor.Application.Colour = Brushes.Blue;
         _editor.Editor.RedrawLinks();
         Frame.Must().NotBe(_before);
      }

      [XFOnUIThread] public void is_asked_anew_when_the_theme_changes()
      {
         var asked = _editor.Application.AskedFor.Count;
         _editor.Window.Theme = ThemeVariant.Dark;
         _editor.Application.AskedFor.Count.Must().BeGreaterThan(asked);
      }
   }
}
