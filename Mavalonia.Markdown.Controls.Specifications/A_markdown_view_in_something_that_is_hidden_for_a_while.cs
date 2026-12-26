using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>As in a tab that a person leaves and comes back to, while the application gives the view something else to show. Avalonia draws it meanwhile too, but doesn't lay it out.</summary>
public class A_markdown_view_in_something_that_is_hidden_for_a_while
{
   ///<summary>What a view that shows <paramref name="before"/> looks like after it was hidden, drawn as such, and shown again, when it was given <paramref name="meanwhile"/> to show while it was hidden.</summary>
   static string LooksWhenShownAgain(string before, string meanwhile)
   {
      var view = new ViewInAWindow(before);
      view.Window.RenderFrame();
      view.ScrollViewer.IsVisible = false;
      view.View.Markdown = meanwhile;
      view.Window.RenderFrame();
      view.ScrollViewer.IsVisible = true;
      return view.Window.RenderFrame().Fingerprint;
   }

   static string LooksOf(string markdown) => new ViewInAWindow(markdown).Window.RenderFrame().Fingerprint;

   [XFOnUIThread] public void other_text_of_the_same_size_that_it_was_given_meanwhile_is_seen() => LooksWhenShownAgain("one\n\ntext", "one\n\ntxet").Must().Be(LooksOf("one\n\ntxet"));
   [XFOnUIThread] public void code_that_it_was_given_meanwhile_is_seen() => LooksWhenShownAgain("one", "```y\none\n```").Must().Be(LooksOf("```y\none\n```"));
   [XFOnUIThread] public void code_in_another_language_that_it_was_given_meanwhile_is_seen() => LooksWhenShownAgain("```x\none\n```", "```y\none\n```").Must().Be(LooksOf("```y\none\n```"));
}
