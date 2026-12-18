using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

public class When_an_application_labels_a_text_link
{
   const string Original = "Read **alpha** and beta, then gamma.";
   const string Label = "The [literal] *label*";

   static ViewInAWindow Reading()
   {
      var view = new ViewInAWindow(Original);
      view.View.Links = [new(view.RangeOf("gamma"), "third"), new(view.RangeOf("beta"), "second") { Label = "B" }, new(view.RangeOf("alpha"), "first") { Label = Label }];
      return view;
   }

   [XFOnUIThread] public void the_view_displays_each_label_as_literal_text() => Reading().View.DisplayedText.Must().Be($"Read {Label} and B, then gamma.");

   [XFOnUIThread] public void both_labels_and_the_ordinary_link_after_them_open_their_targets() =>
      Reading().Click("alpha").Click("beta").Click("gamma").ClickedLinks.Must().SequenceEqual(["first", "second", "third"]);

   [XFOnUIThread] public void selecting_a_label_copies_its_original_formatted_markdown() =>
      Reading().Select("alpha", "alpha").View.SelectedMarkdown.Must().Be("**alpha**");

   [XFOnUIThread] public void links_set_anew_with_the_same_labels_display_them_and_open_their_new_targets()
   {
      var view = Reading();
      view.View.Links = [new(view.RangeOf("beta"), "new second") { Label = "B" }, new(view.RangeOf("alpha"), "new first") { Label = Label }];
      new { view.View.DisplayedText, Clicked = view.Click("alpha").Click("beta").Click("gamma").ClickedLinks }
        .Must().Satisfy(it => it.DisplayedText == $"Read {Label} and B, then gamma." && it.Clicked.SequenceEqual(["new first", "new second"]));
   }

   [XFOnUIThread] public void links_set_anew_with_another_label_over_the_same_text_display_that_label()
   {
      var view = Reading();
      view.View.Links = [new(view.RangeOf("beta"), "second") { Label = "Another" }, new(view.RangeOf("alpha"), "first") { Label = Label }];
      view.View.DisplayedText.Must().Be($"Read {Label} and Another, then gamma.");
   }

   [XFOnUIThread] public void the_same_labels_over_markdown_set_anew_are_displayed_in_it()
   {
      var view = Reading();
      view.View.Markdown = Original + " And delta.";
      view.View.DisplayedText.Must().Be($"Read {Label} and B, then gamma. And delta.");
   }

   [XFOnUIThread] public void removing_the_links_restores_the_original_text()
   {
      var view = Reading().View;
      view.Links = [];
      view.DisplayedText.Must().Be(view.PlainText.Value);
   }

   [XFOnUIThread] public void a_label_in_code_wraps_across_lines_and_clicking_its_last_line_opens_it()
   {
      var view = new ViewInAWindow("Inline `alpha` code.");
      var range = view.RangeOf("alpha");
      view.View.Links = [new(range, "code") { Label = string.Join(" ", Enumerable.Repeat("long label", 25)) }];
      view.Window.RenderFrame();
      var lines = view.View.BoundsOf(range);
      lines.Count.Must().BeGreaterThan(1);
      view.Window.Click(view.Window.PointOf(view.View, lines[^1].Center));
      view.ClickedLinks.Must().SequenceEqual(["code"]);
   }
}
