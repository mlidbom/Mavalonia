using Avalonia.Input.Platform;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

///<summary>
/// A <see cref="TextLink"/> with a <see cref="TextLink.CopiedTarget"/>, such as over a path in a message in Cloyt: its <see cref="TextLink.Target"/> is an address
/// that only Cloyt understands, and what a person wants to paste elsewhere is the path.
///</summary>
public class When_an_application_says_what_is_copied_of_a_link
{
   const string Target = "cloyt:code?reference=Shop.cs&start=5";
   const string CopiedTarget = @"C:\Shop\Shop.cs";

   readonly ViewInAWindow _view;

   When_an_application_says_what_is_copied_of_a_link(string markdown, Func<ViewInAWindow, IReadOnlyList<TextLink>> links)
   {
      _view = new ViewInAWindow(markdown);
      _view.View.Links = links(_view);
   }

   static TextLink WithACopiedTarget(ViewInAWindow view, string text) => new(view.RangeOf(text), Target) { CopiedTarget = CopiedTarget };
   static TextLink WithoutOne(ViewInAWindow view, string text) => new(view.RangeOf(text), "code://without");

   async Task<string?> CopiedByTheMenuAt(string text)
   {
      _view.Window.RightClick(_view.CenterOf(text));
      IDesktop.Current.GetOpenMenu().Choose("Copy link");
      return await _view.Window.Clipboard.TryGetTextAsync();
   }

   public class over_a_word() : When_an_application_says_what_is_copied_of_a_link("Open Shop.cs now.", view => [WithACopiedTarget(view, "Shop.cs")])
   {
      [XFOnUIThread] public async Task the_menu_copies_that() => (await CopiedByTheMenuAt("Shop.cs")).Must().Be(CopiedTarget);
      [XFOnUIThread] public void a_click_tells_the_target() => _view.Click("Shop.cs").ClickedLinks.Must().SequenceEqual([Target]);
      [XFOnUIThread] public void the_view_tells_the_target() => _view.View.TargetOfTheLinkAt(_view.CenterOf("Shop.cs")).Must().Be(Target);
   }

   public class over_another_word() : When_an_application_says_what_is_copied_of_a_link("Open Shop.cs or Cart.cs now.", view => [WithACopiedTarget(view, "Shop.cs"), WithoutOne(view, "Cart.cs")])
   {
      [XFOnUIThread] public async Task the_menu_copies_the_target_of_the_one_that_it_says_nothing_of() => (await CopiedByTheMenuAt("Cart.cs")).Must().Be("code://without");
   }

   public class over_a_link_written_in_the_markdown() : When_an_application_says_what_is_copied_of_a_link("Open [Shop.cs](https://shop.cs) now.", view => [WithACopiedTarget(view, "Shop.cs")])
   {
      [XFOnUIThread] public async Task the_menu_copies_the_target_written_in_the_markdown() => (await CopiedByTheMenuAt("Shop.cs")).Must().Be("https://shop.cs");
   }

   ///<summary>Where links overlap, the last of them is clicked, so it's the one that is copied there.</summary>
   public class overlapped_by_one_after_it_that_it_says_nothing_of() : When_an_application_says_what_is_copied_of_a_link("Open Shop.cs now.", view => [WithACopiedTarget(view, "Shop.cs"), WithoutOne(view, "Shop.cs")])
   {
      [XFOnUIThread] public async Task the_menu_copies_the_target_of_the_last() => (await CopiedByTheMenuAt("Shop.cs")).Must().Be("code://without");
   }
}
