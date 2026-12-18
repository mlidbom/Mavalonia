using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

///<summary>
/// A <see cref="TextLink"/> is drawn in its own <see cref="TextLink.Foreground"/>, such as purple, on a lavender <see cref="TextHighlight"/>, for the part of a name
/// of code that Cloyt finds whole only in another worktree: in <c>NewOrder.Save</c>, <c>NewOrder.</c> is purple and <c>Save</c> in the colour of links.<br/>
/// What a link is drawn as is compared, pixel for pixel, with a view where all the links are in the colour of links, and that colour is the link's own.
///</summary>
public class When_an_application_colours_a_link
{
   static readonly IBrush Purple = new ImmutableSolidColorBrush(Color.Parse("#56208E"));
   static readonly IBrush Lavender = new ImmutableSolidColorBrush(Color.Parse("#E8D4FF"));
   static readonly IBrush AMatch = new ImmutableSolidColorBrush(Color.Parse("#FBE38E"));

   readonly string _markdown;
   readonly ThemeVariant? _theme;

   ///<summary>What is done to the view, in order, to be done to each view that it's compared with too.</summary>
   readonly List<Action<ViewInAWindow>> _done = [];

   readonly ViewInAWindow _view;

   When_an_application_colours_a_link(string markdown, Func<ViewInAWindow, IReadOnlyList<TextLink>> links, ThemeVariant? theme = null)
   {
      _markdown = markdown;
      _theme = theme;
      _view = new ViewInAWindow(markdown, theme);
      Do(view => view.View.Links = links(view));
   }

   ///<summary>Does <paramref name="what"/> to the view, and to each view that it's compared with.</summary>
   void Do(Action<ViewInAWindow> what)
   {
      what(_view);
      _done.Add(what);
   }

   static TextLink Coloured(ViewInAWindow view, string text) => new(view.RangeOf(text), "cloyt://coloured") { Foreground = Purple };
   static TextLink Uncoloured(ViewInAWindow view, string text) => new(view.RangeOf(text), "cloyt://uncoloured");

   bool IsDrawnInItsOwnColour(string text, IBrush? colour = null) => _view.IsDrawnAsIn(InTheColourOfLinks(colour ?? Purple), text);
   bool IsDrawnInTheColourOfLinks(string text) => _view.IsDrawnAsIn(InTheColourOfLinks(null), text);

   ///<summary>The view as it is, but with each link in the colour of links, and that colour <paramref name="colour"/>, or the view's own when null.</summary>
   ViewInAWindow InTheColourOfLinks(IBrush? colour)
   {
      var view = new ViewInAWindow(_markdown, _theme);
      foreach(var what in _done) what(view);
      view.View.Links = [..view.View.Links.Select(it => it with { Foreground = null })];
      if(colour is not null) view.View.LinkForeground = colour;
      return view;
   }

   public class over_a_word() : When_an_application_colours_a_link("Call NewOrder now.", view => [Coloured(view, "NewOrder")])
   {
      [XFOnUIThread] public void it_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();

      [XFOnUIThread] public void it_is_drawn_in_its_own_colour_whatever_the_colour_of_links_is()
      {
         _view.View.LinkForeground = Brushes.Orange;
         IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
      }

      [XFOnUIThread] public void set_anew_in_another_colour_it_is_drawn_in_that_one()
      {
         _view.Window.RenderFrame();
         Do(view => view.View.Links = [..view.View.Links.Select(it => it with { Foreground = Brushes.Green })]);
         IsDrawnInItsOwnColour("NewOrder", Brushes.Green).Must().BeTrue();
      }
   }

   public class beside_an_uncoloured_one() : When_an_application_colours_a_link("Call NewOrder.Save now.", view => [Coloured(view, "NewOrder."), Uncoloured(view, "Save")])
   {
      [XFOnUIThread] public void the_coloured_one_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
      [XFOnUIThread] public void the_uncoloured_one_is_drawn_in_the_colour_of_links() => IsDrawnInTheColourOfLinks("Save").Must().BeTrue();
   }

   public class beside_an_uncoloured_one_in_inline_code() : When_an_application_colours_a_link("Call `NewOrder.Save` now.", view => [Coloured(view, "NewOrder."), Uncoloured(view, "Save")])
   {
      [XFOnUIThread] public void the_coloured_one_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
      [XFOnUIThread] public void the_uncoloured_one_is_drawn_in_the_colour_of_links() => IsDrawnInTheColourOfLinks("Save").Must().BeTrue();
   }

   public class beside_an_uncoloured_one_in_a_code_block() : When_an_application_colours_a_link("```cs\nNewOrder.Save();\n```", view => [Coloured(view, "NewOrder."), Uncoloured(view, "Save")])
   {
      [XFOnUIThread] public void the_coloured_one_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
      [XFOnUIThread] public void the_uncoloured_one_is_drawn_in_the_colour_of_links() => IsDrawnInTheColourOfLinks("Save").Must().BeTrue();
   }

   public class in_a_code_block_without_colours : When_an_application_colours_a_link
   {
      public in_a_code_block_without_colours() : base("```cs\nNewOrder.Save();\n```", view => [Coloured(view, "NewOrder.")]) => Do(view => view.View.ColoursCode = false);

      [XFOnUIThread] public void it_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
   }

   public class with_a_label() : When_an_application_colours_a_link("Call NewOrder now.", view => [Coloured(view, "NewOrder") with { Label = "Order" }])
   {
      [XFOnUIThread] public void the_label_is_drawn_in_its_own_colour() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
   }

   public class over_a_link_written_in_the_markdown() : When_an_application_colours_a_link("Call [NewOrder](https://new.order) now.", view => [Coloured(view, "NewOrder")])
   {
      [XFOnUIThread] public void it_is_drawn_in_its_own_colour_in_place_of_the_colour_of_that_link() => IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
   }

   ///<summary>Where links overlap, the last of them is clicked, so it's the one whose colour is drawn there.</summary>
   public class overlapped_by_an_uncoloured_one_after_it() : When_an_application_colours_a_link("Call NewOrder now.", view => [Coloured(view, "NewOrder"), Uncoloured(view, "Order")])
   {
      [XFOnUIThread] public void what_only_the_coloured_one_is_over_is_drawn_in_its_colour() => IsDrawnInItsOwnColour("New").Must().BeTrue();
      [XFOnUIThread] public void what_both_are_over_is_drawn_in_the_colour_of_links() => IsDrawnInTheColourOfLinks("Order").Must().BeTrue();
   }

   ///<summary>Where links overlap, the last of them is clicked, so it's the one whose colour is drawn there.</summary>
   public class overlapping_an_uncoloured_one_before_it() : When_an_application_colours_a_link("Call NewOrder now.", view => [Uncoloured(view, "NewOrder"), Coloured(view, "Order")])
   {
      [XFOnUIThread] public void what_only_the_uncoloured_one_is_over_is_drawn_in_the_colour_of_links() => IsDrawnInTheColourOfLinks("New").Must().BeTrue();
      [XFOnUIThread] public void what_both_are_over_is_drawn_in_the_colour_of_the_coloured_one() => IsDrawnInItsOwnColour("Order").Must().BeTrue();
   }

   ///<summary>The lavender behind it is a highlight, so the text is drawn over it, as over any highlight. Cloyt underlines such a link dotted, so it's dotted here too.</summary>
   public class on_a_highlight : When_an_application_colours_a_link
   {
      public on_a_highlight() : base("Call `NewOrder.Save` now.", view => [Coloured(view, "NewOrder.") with { Underline = LinkUnderline.Dotted }, Uncoloured(view, "Save")]) =>
         Do(view => view.View.Highlights = [new TextHighlight(view.RangeOf("NewOrder."), Lavender)]);

      [XFOnUIThread] public void it_is_drawn_in_its_own_colour()
      {
         _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight");
         IsDrawnInItsOwnColour("NewOrder").Must().BeTrue();
      }

      public class under_a_highlight_after_it : on_a_highlight
      {
         public under_a_highlight_after_it() => Do(view => view.View.Highlights = [..view.View.Highlights, new TextHighlight(view.RangeOf("Order"), AMatch)]);

         [XFOnUIThread] public void it_is_drawn_in_its_own_colour_over_both()
         {
            _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight, under a highlight of a search");
            IsDrawnInItsOwnColour("Order").Must().BeTrue();
         }
      }

      public class under_the_selection : on_a_highlight
      {
         public under_the_selection() => Do(view => view.Select("Order", to: "Save"));

         [XFOnUIThread] public void it_is_drawn_in_its_own_colour_over_the_selection()
         {
            _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight, under the selection");
            IsDrawnInItsOwnColour("Order").Must().BeTrue();
         }
      }
   }

   ///<summary>In the dark, Cloyt draws such a link pale on a dark lavender.</summary>
   public class on_a_highlight_in_the_dark : When_an_application_colours_a_link
   {
      static readonly IBrush PaleLavender = new ImmutableSolidColorBrush(Color.Parse("#F1DFFF"));
      static readonly IBrush DarkLavender = new ImmutableSolidColorBrush(Color.Parse("#55316E"));
      static readonly IBrush AMatchInTheDark = new ImmutableSolidColorBrush(Color.Parse("#5E5020"));

      public on_a_highlight_in_the_dark() : base("Call `NewOrder.Save` now.",
                                                 view => [Coloured(view, "NewOrder.") with { Foreground = PaleLavender, Underline = LinkUnderline.Dotted }, Uncoloured(view, "Save")],
                                                 ThemeVariant.Dark) =>
         Do(view => view.View.Highlights = [new TextHighlight(view.RangeOf("NewOrder."), DarkLavender)]);

      [XFOnUIThread] public void it_is_drawn_in_its_own_colour()
      {
         _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight, in the dark");
         IsDrawnInItsOwnColour("NewOrder", PaleLavender).Must().BeTrue();
      }

      public class under_a_highlight_after_it : on_a_highlight_in_the_dark
      {
         public under_a_highlight_after_it() => Do(view => view.View.Highlights = [..view.View.Highlights, new TextHighlight(view.RangeOf("Order"), AMatchInTheDark)]);

         [XFOnUIThread] public void it_is_drawn_in_its_own_colour_over_both()
         {
            _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight, under a highlight of a search, in the dark");
            IsDrawnInItsOwnColour("Order", PaleLavender).Must().BeTrue();
         }
      }

      public class under_the_selection : on_a_highlight_in_the_dark
      {
         public under_the_selection() => Do(view => view.Select("Order", to: "Save"));

         [XFOnUIThread] public void it_is_drawn_in_its_own_colour_over_the_selection()
         {
            _view.Window.RenderFrame().SaveForInspectionAs("A coloured link on a highlight, under the selection, in the dark");
            IsDrawnInItsOwnColour("Order", PaleLavender).Must().BeTrue();
         }
      }
   }
}
