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

   [XFOnUIThread] public void removing_the_links_restores_the_original_text()
   {
      var view = Reading().View;
      view.Links = [];
      view.DisplayedText.Must().Be(view.PlainText.Value);
   }

   [XFOnUIThread] public void a_link_written_in_the_markdown_keeps_its_label_and_target()
   {
      var view = new ViewInAWindow("See [alpha](original).");
      view.View.Links = [new(view.RangeOf("alpha"), "application") { Label = Label }];
      (view.View.DisplayedText, Target: view.Click("alpha").ClickedLinks.Single()).Must().Be(("See alpha.", "original"));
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
