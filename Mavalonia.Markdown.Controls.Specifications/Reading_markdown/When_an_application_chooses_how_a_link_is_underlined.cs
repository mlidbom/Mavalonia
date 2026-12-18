using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

///<summary>
/// A <see cref="TextLink"/> is underlined as its <see cref="TextLink.Underline"/> says, such as dotted for the part of a name of code that Cloyt finds whole
/// only in another worktree: in <c>NewOrder.Save</c>, <c>NewOrder.</c> is dotted and <c>Save</c> solid.<br/>
/// The underline is read from the row of pixels under the text, so the texts here have no chars that reach below the line, as g does.
///</summary>
public class When_an_application_chooses_how_a_link_is_underlined
{
   readonly ViewInAWindow _view;

   When_an_application_chooses_how_a_link_is_underlined(string markdown, Func<ViewInAWindow, IReadOnlyList<TextLink>> links)
   {
      _view = new ViewInAWindow(markdown);
      _view.View.Links = links(_view);
   }

   static TextLink Dotted(ViewInAWindow view, string text) => new(view.RangeOf(text), "cloyt://dotted") { Underline = LinkUnderline.Dotted };
   static TextLink Solid(ViewInAWindow view, string text) => new(view.RangeOf(text), "cloyt://solid") { Underline = LinkUnderline.Solid };

   public class dotted_over_a_word() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder now.", view => [Dotted(view, "NewOrder")])
   {
      [XFOnUIThread] public void it_is_drawn_dotted() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
      [XFOnUIThread] public void a_click_on_it_tells_its_target() => _view.Click("NewOrder").ClickedLinks.Must().SequenceEqual(["cloyt://dotted"]);
   }

   public class solid_over_a_word() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder now.", view => [Solid(view, "NewOrder")])
   {
      [XFOnUIThread] public void it_is_drawn_solid() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsSolid);

      [XFOnUIThread] public void it_looks_as_one_that_says_nothing_of_its_underline_does()
      {
         var unsaid = new ViewInAWindow("Call NewOrder now.");
         unsaid.View.Links = [new TextLink(unsaid.RangeOf("NewOrder"), "cloyt://solid")];
         _view.Window.RenderFrame().Fingerprint.Must().Be(unsaid.Window.RenderFrame().Fingerprint);
      }
   }

   public class dotted_beside_solid() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder.Save now.", view => [Dotted(view, "NewOrder."), Solid(view, "Save")])
   {
      [XFOnUIThread] public void the_dotted_one_is_drawn_dotted()
      {
         _view.Window.RenderFrame().SaveForInspectionAs("A dotted link beside a solid one");
         _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
      }

      [XFOnUIThread] public void the_solid_one_is_drawn_solid() => _view.UnderlineOf("Save").Must().Satisfy(it => it.IsSolid);
      [XFOnUIThread] public void a_click_on_each_tells_its_own_target() => _view.Click("NewOrder").Click("Save").ClickedLinks.Must().SequenceEqual(["cloyt://dotted", "cloyt://solid"]);

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_dotted_one_tells_its_target_with_Ctrl() =>
         _view.ClickWithCtrl("NewOrder").LinkClicks.Select(it => (it.Target, it.KeyModifiers)).Must().SequenceEqual([("cloyt://dotted", KeyModifiers.Control)]);
   }

   public class dotted_beside_solid_in_inline_code() : When_an_application_chooses_how_a_link_is_underlined("Call `NewOrder.Save` now.", view => [Dotted(view, "NewOrder."), Solid(view, "Save")])
   {
      [XFOnUIThread] public void the_dotted_one_is_drawn_dotted() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
      [XFOnUIThread] public void the_solid_one_is_drawn_solid() => _view.UnderlineOf("Save").Must().Satisfy(it => it.IsSolid);
   }

   public class dotted_beside_solid_in_a_code_block() : When_an_application_chooses_how_a_link_is_underlined("```cs\nNewOrder.Save();\n```", view => [Dotted(view, "NewOrder."), Solid(view, "Save")])
   {
      [XFOnUIThread] public void the_dotted_one_is_drawn_dotted()
      {
         _view.Window.RenderFrame().SaveForInspectionAs("A dotted link beside a solid one in code");
         _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
      }

      [XFOnUIThread] public void the_solid_one_is_drawn_solid() => _view.UnderlineOf("Save").Must().Satisfy(it => it.IsSolid);
   }

   public class dotted_in_a_code_block_without_colours : When_an_application_chooses_how_a_link_is_underlined
   {
      public dotted_in_a_code_block_without_colours() : base("```cs\nNewOrder.Save();\n```", view => [Dotted(view, "NewOrder.")]) => _view.View.ColoursCode = false;

      [XFOnUIThread] public void it_is_drawn_dotted() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
   }

   public class dotted_with_a_label() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder now.", view => [Dotted(view, "NewOrder") with { Label = "Order" }])
   {
      [XFOnUIThread] public void the_label_is_drawn_dotted() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
   }

   public class dotted_over_a_link_written_in_the_markdown() : When_an_application_chooses_how_a_link_is_underlined("Call [NewOrder](https://new.order) now.", view => [Dotted(view, "NewOrder")])
   {
      [XFOnUIThread] public void it_is_drawn_dotted_in_place_of_the_solid_underline_of_that_link() => _view.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
   }

   ///<summary>Where links overlap, the last of them is clicked, so it's the one whose underline is drawn there.</summary>
   public class dotted_overlapped_by_solid_after_it() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder now.", view => [Dotted(view, "NewOrder"), Solid(view, "Order")])
   {
      [XFOnUIThread] public void what_only_the_dotted_one_is_over_is_drawn_dotted() => _view.UnderlineOf("New").Must().Satisfy(it => it.IsDotted);
      [XFOnUIThread] public void what_both_are_over_is_drawn_solid() => _view.UnderlineOf("Order").Must().Satisfy(it => it.IsSolid);
   }

   ///<summary>Where links overlap, the last of them is clicked, so it's the one whose underline is drawn there.</summary>
   public class solid_overlapped_by_dotted_after_it() : When_an_application_chooses_how_a_link_is_underlined("Call NewOrder now.", view => [Solid(view, "NewOrder"), Dotted(view, "Order")])
   {
      [XFOnUIThread] public void what_only_the_solid_one_is_over_is_drawn_solid() => _view.UnderlineOf("New").Must().Satisfy(it => it.IsSolid);
      [XFOnUIThread] public void what_both_are_over_is_drawn_dotted() => _view.UnderlineOf("Order").Must().Satisfy(it => it.IsDotted);
   }
}
