using Avalonia;
using Avalonia.Layout;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

public abstract partial class In_a_view
{
   ///<summary>As <see cref="ShowDrawn"/>, in a view that is <paramref name="width"/> wide, where the diagram may be drawn small.</summary>
   static ViewInAWindow ShowDrawnWithin(double width, string description) => ShowDrawnWithin(width, description, $"before\n\n{ADiagram.InMarkdown(description)}\n\nafter");

   ///<summary>A view that is <paramref name="width"/> wide, in which the diagram of <paramref name="description"/>, which is in <paramref name="markdown"/>, is drawn.</summary>
   static ViewInAWindow ShowDrawnWithin(double width, string description, string markdown)
   {
      var view = Show("");
      view.View.Width = width;
      ShowDrawnIn(view, description, markdown);
      return view;
   }

   ///<summary>Has <paramref name="view"/> show <paramref name="markdown"/>, and waits until the diagram of <paramref name="description"/> in it is drawn, however small.</summary>
   static void ShowDrawnIn(ViewInAWindow view, string description, string markdown)
   {
      view.View.Markdown = markdown;
      view.Window.RenderFramesUntil(() => view.View.BoundsOf(view.RangeOf(description)).Count == 1);
   }

   ///<summary>Where the view shows something, inside its padding.</summary>
   static Rect InsideThePadding(ViewInAWindow view) => new Rect(view.Window.PointOf(view.View, default), view.View.Bounds.Size).Deflate(10);

   ///<summary>How many pixels of <paramref name="area"/> of the window are others while the pointer is at <paramref name="point"/> than while it's at the text after the diagram.</summary>
   static int PixelsThatChangeWithThePointerAt(ViewInAWindow view, Point point, Rect area)
   {
      view.Window.MoveThePointerTo(view.CenterOf("after"));
      var without = view.Window.RenderFrame();
      view.Window.MoveThePointerTo(point);
      return view.Window.RenderFrame().PixelsThatDifferFrom(without, PixelRect.FromRect(area, scale: 1)).Sum();
   }

   ///<summary>The points <paramref name="step"/> from one another in the middle of <paramref name="bounds"/>, from left to right.</summary>
   static IReadOnlyList<Point> PointsAcross(Rect bounds, double step) => [..Enumerable.Range(0, (int)(bounds.Width / step)).Select(it => new Point(bounds.Left + (it + 0.5) * step, bounds.Center.Y))];

   public class too_narrow_for_them_beside_the_buttons : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawnWithin(360, ADiagram.Description);

      [XFOnUIThread] public void they_are_over_the_diagram_and_the_buttons_above_it()
      {
         var links = LinksWithThePointerAt(_view, _view.CenterOf(ADiagram.Description));
         _view.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram in a narrow view");
         var diagram = InTheWindow(_view, ADiagram.Description);
         var right = InsideThePadding(_view).Right;
         new
         {
            linksOverIt = links.Count(it => it.Bounds.Top >= diagram.Top && it.Bounds.Bottom <= diagram.Bottom && it.Bounds.Right <= right),
            buttonsAboveIt = BoundsOfTheButtons(_view).Count(it => it.Bottom <= diagram.Top && it.Right <= right)
         }.Must().Be(new { linksOverIt = 2, buttonsAboveIt = 2 });
      }
   }

   public class too_narrow_for_them_beside_one_another : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawnWithin(170, ADiagram.Description);

      Rect Diagram => InTheWindow(_view, ADiagram.Description);
      IReadOnlyList<ShownLink> Links => LinksWithThePointerAt(_view, Diagram.Center);

      [XFOnUIThread] public void all_of_them_is_seen_one_below_the_other_between_the_diagram_and_the_text_after_it()
      {
         var links = Links;
         _view.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram in a very narrow view");
         var (inside, after) = (InsideThePadding(_view), InTheWindow(_view, "after"));
         new
         {
            targets = string.Join(' ', links.Select(it => it.Target)),
            areBetween = links.All(it => it.Bounds.Top >= Diagram.Bottom && it.Bounds.Bottom <= after.Top),
            areInside = links.All(it => it.Bounds.Left >= inside.Left && it.Bounds.Right < inside.Right - 2),
            areBelowOneAnother = links[0].Bounds.Bottom <= links[1].Bounds.Top
         }.Must().Be(new { targets = string.Join(' ', BothPages), areBetween = true, areInside = true, areBelowOneAnother = true });
      }

      [XFOnUIThread] public void they_hide_nothing_and_move_nothing()
      {
         var (inside, below) = (InsideThePadding(_view), Links[0].Bounds.Top - 30);
         var after = InTheWindow(_view, "after");
         new
         {
            inTheDiagram = PixelsThatChangeWithThePointerAt(_view, Diagram.Center, new Rect(Diagram.TopLeft, new Point(inside.Right, below))),
            inTheTextAfterIt = PixelsThatChangeWithThePointerAt(_view, Diagram.Center, new Rect(after.TopLeft, new Point(inside.Right, after.Bottom)))
         }.Must().Be(new { inTheDiagram = 0, inTheTextAfterIt = 0 });
      }

      [XFOnUIThread] public void they_stay_while_the_pointer_goes_down_to_them_as_the_buttons_do()
      {
         var last = Links[1].Bounds.Center;
         for(var y = Diagram.Center.Y; y <= last.Y; y += 2)
         {
            TargetsWithThePointerAt(_view, new Point(last.X, y)).Must().SequenceEqual(BothPages);
            BoundsOfTheButtons(_view).Count.Must().Be(2);
         }
      }

      [XFOnUIThread] public void a_click_on_each_tells_the_application_where_it_leads()
      {
         foreach(var link in Links) _view.Window.Click(link.Bounds.Center);
         _view.ClickedLinks.Must().SequenceEqual(BothPages);
      }
   }

   public class where_the_name_of_the_type_is_wider_than_the_view : In_a_view
   {
      const string Description = "architecture-beta\n    group api(cloud)[API]\n    service db(database)[Database] in api";

      readonly ViewInAWindow _view = ShowDrawnWithin(150, Description);

      [XFOnUIThread] public void the_name_is_on_several_lines_so_that_all_of_it_is_seen()
      {
         var (inside, diagram) = (InsideThePadding(_view), InTheWindow(_view, Description));
         var atTheEdge = PixelsThatChangeWithThePointerAt(_view, diagram.Center, new Rect(inside.Right - 1, diagram.Top, 5, inside.Bottom - diagram.Top));
         _view.Window.RenderFrame().SaveForInspectionAs("A long name of a type in the caption of a diagram in a very narrow view");
         new { atTheEdge, links = ShownLink.In(_view).Count }.Must().Be(new { atTheEdge = 0, links = 2 });
      }
   }

   ///<summary>As many of these are, whose boxes are in a row that is far wider than the view.</summary>
   public class where_the_diagram_is_drawn_so_small_that_they_would_hide_most_of_it : In_a_view
   {
      static readonly string Description = ADiagram.DescriptionOfAWideOne;

      static void EachPlaceOnItOpensIt(ViewInAWindow view)
      {
         var opened = new UnshownCodeWindows();
         view.View.ShowCodeWindow = opened.Add;
         var points = PointsAcross(InTheWindow(view, Description), step: 10);
         foreach(var point in points)
         {
            view.Window.MoveThePointerTo(point);
            view.Window.Click(point);
         }

         new { opened = opened.All.Count, clickedLinks = view.LinkClicks.Count }.Must().Be(new { opened = points.Count, clickedLinks = 0 });
      }

      static void TheyAreAllSeenBelowIt(ViewInAWindow view)
      {
         var (diagram, after, inside) = (InTheWindow(view, Description), InTheWindow(view, "after"), InsideThePadding(view));
         LinksWithThePointerAt(view, diagram.Center).Select(it => it.Bounds.Top >= diagram.Bottom && it.Bounds.Bottom <= after.Top && it.Bounds.Right < inside.Right - 2).Must().SequenceEqual([true, true]);
      }

      public class in_a_narrow_view : where_the_diagram_is_drawn_so_small_that_they_would_hide_most_of_it
      {
         readonly ViewInAWindow _view = ShowDrawnWithin(420, Description);

         [XFOnUIThread] public void they_are_below_it() => TheyAreAllSeenBelowIt(_view);
         [XFOnUIThread] public void a_click_anywhere_on_it_opens_it() => EachPlaceOnItOpensIt(_view);

         [XFOnUIThread] public void they_are_seen()
         {
            _view.Window.MoveThePointerTo(InTheWindow(_view, Description).Center);
            _view.Window.RenderFrame().SaveForInspectionAs("The caption of a small diagram in a narrow view");
         }
      }

      public class in_a_very_narrow_view : where_the_diagram_is_drawn_so_small_that_they_would_hide_most_of_it
      {
         readonly ViewInAWindow _view = ShowDrawnWithin(170, Description);

         [XFOnUIThread] public void they_are_below_it() => TheyAreAllSeenBelowIt(_view);
         [XFOnUIThread] public void a_click_anywhere_on_it_opens_it() => EachPlaceOnItOpensIt(_view);

         [XFOnUIThread] public void they_are_seen()
         {
            _view.Window.MoveThePointerTo(InTheWindow(_view, Description).Center);
            _view.Window.RenderFrame().SaveForInspectionAs("The caption of a small diagram in a very narrow view");
         }
      }

      public class in_a_view_with_room_for_them_beside_its_buttons_until_there_is_one_to_open_it : where_the_diagram_is_drawn_so_small_that_they_would_hide_most_of_it
      {
         readonly ViewInAWindow _view = ViewInAWindow.OfAnotherProgram("");

         public in_a_view_with_room_for_them_beside_its_buttons_until_there_is_one_to_open_it()
         {
            _view.View.Width = 480;
            ShowDrawnIn(_view, Description, $"before\n\n{ADiagram.InMarkdown(Description)}\n\nafter");
         }

         [XFOnUIThread] public void they_are_above_it_until_then_and_below_it_from_then_on()
         {
            var diagram = InTheWindow(_view, Description);
            LinksWithThePointerAt(_view, diagram.Center).Select(it => it.Bounds.Bottom <= diagram.Top).Must().SequenceEqual([true, true]);
            _view.View.ShowCodeWindow = _ => Task.CompletedTask;
            _view.Window.RenderFrame();
            TheyAreAllSeenBelowIt(_view);
         }
      }
   }

   public class in_a_list : In_a_view
   {
      ///<summary>With room for both links beside one another from where the text before the list starts, but not from where the diagram does.</summary>
      readonly ViewInAWindow _view = ShowDrawnWithin(240, ADiagram.Description, $"before\n\n- {ADiagram.Markdown.ReplaceLineEndings("\n  ")}\n\nafter");

      [XFOnUIThread] public void all_of_them_is_seen_below_the_diagram_and_no_further_to_the_left()
      {
         var (diagram, after, inside) = (InTheWindow(_view, ADiagram.Description), InTheWindow(_view, "after"), InsideThePadding(_view));
         LinksWithThePointerAt(_view, diagram.Center).Select(it => it.Bounds.Top >= diagram.Bottom && it.Bounds.Bottom <= after.Top && it.Bounds.Left >= diagram.Left && it.Bounds.Right < inside.Right - 2).Must().SequenceEqual([true, true]);
      }
   }

   public class in_a_quote : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawnWithin(170, ADiagram.Description, $"before\n\n> {ADiagram.Markdown.ReplaceLineEndings("\n> ")}\n\nafter");

      [XFOnUIThread] public void the_bar_to_the_left_of_the_quote_goes_on_beside_them()
      {
         var links = LinksWithThePointerAt(_view, _view.CenterOf(ADiagram.Description));
         var toTheLeftOfThem = new Rect(new Point(InsideThePadding(_view).Left, links[0].Bounds.Top), links[1].Bounds.BottomLeft);
         FrameWithLinesIn(Brushes.Orange).PixelsThatDifferFrom(FrameWithLinesIn(Brushes.Blue), PixelRect.FromRect(toTheLeftOfThem, scale: 1)).Must().Satisfy(it => it.Count > 20 && it.All(row => row > 0));
      }

      RenderedFrame FrameWithLinesIn(IBrush colour)
      {
         _view.View.LineBrush = colour;
         return _view.Window.RenderFrame();
      }
   }

   ///<summary>As in the bubble of a message in a chat, which is as wide as it asks to be: laid out at that width, all is to be where it is at the width that it was offered.</summary>
   public class of_a_small_diagram_in_a_view_as_wide_as_what_it_shows : In_a_view
   {
      const string Description = "flowchart LR\n    a --> b";
      const double WidthThatItIsOffered = 420;

      static readonly string Markdown = $"{ADiagram.InMarkdown(Description)}\n\nafter";

      readonly ViewInAWindow _view = ShowOnTheLeft(it => it.MaxWidth = WidthThatItIsOffered);

      static ViewInAWindow ShowOnTheLeft(Action<MarkdownView> limitTheWidth)
      {
         var view = Show("");
         view.View.HorizontalAlignment = HorizontalAlignment.Left;
         limitTheWidth(view.View);
         ShowDrawnIn(view, Description, Markdown);
         return view;
      }

      [XFOnUIThread] public void they_are_where_they_are_in_a_view_of_the_width_that_it_is_offered()
      {
         var ofThatWidth = ShowOnTheLeft(it => it.Width = WidthThatItIsOffered);
         PlacesOfTheLinksAndTheTextAfterThem(_view).Must().SequenceEqual(PlacesOfTheLinksAndTheTextAfterThem(ofThatWidth));
      }

      static IReadOnlyList<Rect> PlacesOfTheLinksAndTheTextAfterThem(ViewInAWindow view) => [..LinksWithThePointerAt(view, view.CenterOf(Description)).Select(it => it.Bounds), InTheWindow(view, "after")];
   }

   public class of_code_with_an_error_in_a_very_narrow_one : In_a_view
   {
      readonly ViewInAWindow _view = Show("");

      public of_code_with_an_error_in_a_very_narrow_one()
      {
         _view.View.Width = 170;
         _view.View.Markdown = $"{ADiagram.InMarkdown(ADiagram.DescriptionWithAnError)}\n\nafter";
         _view.Window.RenderFramesUntil(() => _view.CenterOf("after").Y > _view.CenterOf("Total").Y + 150);
      }

      [XFOnUIThread] public void they_are_below_the_error_and_hide_nothing()
      {
         var links = LinksWithThePointerAt(_view, _view.CenterOf("Total"));
         _view.Window.RenderFrame().SaveForInspectionAs("The caption of code with an error in a very narrow view");
         var (inside, code) = (InsideThePadding(_view), InTheWindow(_view, "classDiagram"));
         new
         {
            targets = string.Join(' ', links.Select(it => it.Target)),
            areInside = links.All(it => it.Bounds.Right < inside.Right - 2 && it.Bounds.Bottom <= InTheWindow(_view, "after").Top),
            hidden = PixelsThatChangeWithThePointerAt(_view, _view.CenterOf("Total"), new Rect(code.TopLeft, new Point(inside.Right, links[0].Bounds.Top - 28)))
         }.Must().Be(new { targets = string.Join(' ', BothPages), areInside = true, hidden = 0 });
      }
   }
}
