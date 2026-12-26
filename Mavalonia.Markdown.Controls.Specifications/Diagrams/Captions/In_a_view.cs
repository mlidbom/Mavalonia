using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

public abstract partial class In_a_view
{
   static readonly string[] BothPages = [ShownLink.OnReadingClassDiagrams, ShownLink.OnWritingClassDiagrams];

   static ViewInAWindow Show(string markdown, ThemeVariant? theme = null)
   {
      var view = new ViewInAWindow(markdown, theme);
      view.Window.RenderFrame();
      return view;
   }

   ///<summary>A view in which the diagram of <paramref name="description"/> is drawn, between two paragraphs.</summary>
   static ViewInAWindow ShowDrawn(string description, ThemeVariant? theme = null)
   {
      var view = Show($"before\n\n{ADiagram.InMarkdown(description)}\n\nafter", theme);
      WaitForTheDiagram(view, description);
      return view;
   }

   ///<summary>All of a diagram is in one place. The code is on lines of its own.</summary>
   static void WaitForTheDiagram(ViewInAWindow view, string description) =>
      view.Window.RenderFramesUntil(() => view.View.BoundsOf(view.RangeOf(description)).Count == 1 && view.BoundsOf(description).Height > 40);

   static IReadOnlyList<ShownLink> LinksWithThePointerAt(ViewInAWindow view, Point point)
   {
      view.Window.MoveThePointerTo(point);
      return ShownLink.In(view);
   }

   static IReadOnlyList<string> TargetsWithThePointerAt(ViewInAWindow view, Point point) => [..LinksWithThePointerAt(view, point).Select(it => it.Target)];

   static IReadOnlyList<Rect> BoundsOfTheButtons(ViewInAWindow view) =>
      [..view.View.GetVisualDescendants().OfType<Button>().Where(it => it.IsEffectivelyVisible).Select(it => new Rect(view.Window.PointOf(it, default), it.Bounds.Size))];

   static Rect InTheWindow(ViewInAWindow view, string text) => new(view.Window.PointOf(view.View, view.BoundsOf(text).TopLeft), view.BoundsOf(text).Size);

   public class of_a_diagram : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawn(ADiagram.Description);

      Point Diagram => _view.CenterOf(ADiagram.Description);
      IReadOnlyList<ShownLink> Links => LinksWithThePointerAt(_view, Diagram);

      [XFOnUIThread] public void there_are_no_links_while_the_pointer_is_elsewhere() => TargetsWithThePointerAt(_view, _view.CenterOf("after")).Must().BeEmpty();
      [XFOnUIThread] public void while_the_pointer_is_at_it_there_are_links_to_a_page_on_reading_it_and_to_one_on_writing_it() => TargetsWithThePointerAt(_view, Diagram).Must().SequenceEqual(BothPages);

      [XFOnUIThread] public void they_go_when_the_pointer_does()
      {
         var before = _view.Window.RenderFrame().Fingerprint;
         _view.Window.MoveThePointerTo(Diagram);
         var with = _view.Window.RenderFrame().Fingerprint;
         _view.Window.MoveThePointerTo(_view.CenterOf("after"));
         new { isAnotherWith = with != before, after = _view.Window.RenderFrame().Fingerprint }.Must().Be(new { isAnotherWith = true, after = before });
      }

      [XFOnUIThread] public void they_are_between_it_and_the_text_before_it_and_move_neither()
      {
         var (before, diagram) = (InTheWindow(_view, "before"), InTheWindow(_view, ADiagram.Description));
         Links.Select(it => it.Bounds.Top >= before.Bottom && it.Bounds.Bottom <= diagram.Top).Must().SequenceEqual([true, true]);
         (InTheWindow(_view, "before"), InTheWindow(_view, ADiagram.Description)).Must().Be((before, diagram));
      }

      [XFOnUIThread] public void they_stay_while_the_pointer_goes_up_to_them_and_look_as_links_there()
      {
         var links = Links;
         links.Count.Must().Be(2);
         foreach(var link in links)
         {
            TargetsWithThePointerAt(_view, link.Bounds.Center).Must().SequenceEqual(BothPages);
            _view.View.Cursor!.ToString().Must().Be(nameof(StandardCursorType.Hand));
         }
      }

      [XFOnUIThread] public void a_click_on_each_tells_the_application_where_it_leads()
      {
         foreach(var link in Links) _view.Window.Click(link.Bounds.Center);
         _view.ClickedLinks.Must().SequenceEqual(BothPages);
      }

      [XFOnUIThread] public async Task the_menu_copies_where_one_leads()
      {
         _view.Window.RightClick(Links[1].Bounds.Center);
         await new MenuOfAControl(_view.View).Choose("Copy link");
         (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be(ShownLink.OnWritingClassDiagrams);
      }

      [XFOnUIThread] public void the_buttons_are_to_the_right_of_them_also_when_there_is_one_to_open_it()
      {
         _view.View.OpenCodeBlockRequested += (_, _) => { };
         _view.Window.RenderFrame();
         var endOfTheLinks = Links[1].Bounds.Right;
         BoundsOfTheButtons(_view).Select(it => it.Left > endOfTheLinks).Must().SequenceEqual([true, true]);
      }

      [XFOnUIThread] public void they_are_seen()
      {
         foreach(var (theme, name) in new[] { (ThemeVariant.Light, "light"), (ThemeVariant.Dark, "dark") })
         {
            var view = ShowDrawn(ADiagram.Description, theme);
            view.View.OpenCodeBlockRequested += (_, _) => { };
            view.Window.MoveThePointerTo(view.CenterOf(ADiagram.Description));
            view.Window.RenderFrame().SaveForInspectionAs($"The caption of a diagram in a view in the {name} theme");
         }
      }
   }

   public class where_text_is_large_and_the_buttons_are_small : In_a_view
   {
      const string Description = "flowchart TD\n    a --> b";

      ///<summary>With less space between the text and the diagram than there is between paragraphs.</summary>
      readonly ViewInAWindow _view = Show($"- before\n- {ADiagram.InMarkdown(Description).ReplaceLineEndings("\n  ")}");

      public where_text_is_large_and_the_buttons_are_small()
      {
         _view.View.Styles.Add(new Style(it => it.OfType<Button>()) { Setters = { new Setter(TemplatedControl.FontSizeProperty, 8.0) } });
         _view.View.FontSize = 22;
         WaitForTheDiagram(_view, Description);
      }

      [XFOnUIThread] public void they_are_between_the_diagram_and_the_text_before_it_too() =>
         LinksWithThePointerAt(_view, _view.CenterOf(Description)).Select(it => it.Bounds.Top >= InTheWindow(_view, "before").Bottom && it.Bounds.Bottom <= InTheWindow(_view, Description).Top).Must().SequenceEqual([true, true]);
   }

   public class as_wide_as_what_it_shows : In_a_view
   {
      const string Description = "flowchart TD\n    a --> b";

      readonly ViewInAWindow _view = Show("");

      public as_wide_as_what_it_shows()
      {
         _view.View.HorizontalAlignment = HorizontalAlignment.Left;
         _view.View.Markdown = ADiagram.InMarkdown(Description);
         WaitForTheDiagram(_view, Description);
      }

      [XFOnUIThread] public void it_has_room_for_the_links_and_the_buttons_beside_one_another_also_when_the_diagram_is_narrow()
      {
         var width = _view.View.Bounds.Width;
         var links = LinksWithThePointerAt(_view, _view.CenterOf(Description));
         _view.Window.RenderFrame();
         new
         {
            links = links.Count,
            areAboveIt = links.All(it => it.Bounds.Bottom <= InTheWindow(_view, Description).Top),
            buttonsAfterThem = BoundsOfTheButtons(_view).Count(it => it.Left > links[^1].Bounds.Right && it.Right <= width),
            _view.View.Bounds.Width
         }.Must().Be(new { links = 2, areAboveIt = true, buttonsAfterThem = 1, Width = width });
      }

      ///<summary>At some of these sizes, such as 16.2, the widths that are added up for that have a slightly larger sum when they're added in another order.</summary>
      [XFOnUIThread] public void it_has_that_room_too_when_its_width_is_not_rounded_to_whole_pixels()
      {
         _view.View.UseLayoutRounding = false;
         for(var tenths = 160; tenths < 170; tenths++)
         {
            _view.View.FontSize = tenths / 10.0;
            _view.Window.RenderFrame();
            var diagram = InTheWindow(_view, Description);
            LinksWithThePointerAt(_view, diagram.Center).Select(it => it.Bounds.Bottom <= diagram.Top).Must().SequenceEqual([true, true]);
         }
      }

      [XFOnUIThread] public void they_go_when_the_pointer_leaves_the_view()
      {
         var without = _view.Window.RenderFrame().Fingerprint;
         _view.Window.MoveThePointerTo(_view.CenterOf(Description));
         _view.Window.MoveThePointerTo(new Point(790, 10));
         _view.Window.RenderFrame().Fingerprint.Must().Be(without);
      }
   }

   ///<summary>As in a window that scrolls sideways.</summary>
   public class in_a_view_that_is_offered_any_width : In_a_view
   {
      readonly ViewInAWindow _view = Show("");

      public in_a_view_that_is_offered_any_width()
      {
         _view.ScrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
         _view.View.HorizontalAlignment = HorizontalAlignment.Left;
         _view.View.OpenCodeBlockRequested += (_, _) => {};
         _view.View.FontSize = 20;
         ShowDrawnIn(_view, ADiagram.Description, ADiagram.Markdown);
      }

      [XFOnUIThread] public void they_are_beside_the_buttons_however_wide_that_makes_the_view()
      {
         var diagram = InTheWindow(_view, ADiagram.Description);
         var links = LinksWithThePointerAt(_view, diagram.Center);
         new
         {
            linksAboveIt = links.Count(it => it.Bounds.Bottom <= diagram.Top),
            buttonsAfterThem = BoundsOfTheButtons(_view).Count(it => it.Left > links[^1].Bounds.Right && it.Right <= InsideThePadding(_view).Right)
         }.Must().Be(new { linksAboveIt = 2, buttonsAfterThem = 2 });
      }
   }

   public class of_code_with_an_error : In_a_view
   {
      readonly ViewInAWindow _view = Show($"before\n\n{ADiagram.InMarkdown(ADiagram.DescriptionWithAnError)}\n\nafter");

      [XFOnUIThread] public void there_are_the_same_links_while_the_pointer_is_at_the_code() => TargetsWithThePointerAt(_view, _view.CenterOf("Total")).Must().SequenceEqual(BothPages);

      [XFOnUIThread] public void there_are_the_same_links_while_the_pointer_is_at_the_error()
      {
         var end = _view.CenterOf("Total");
         _view.Window.RenderFramesUntil(() => _view.CenterOf("after").Y > end.Y + 70);
         TargetsWithThePointerAt(_view, new Point(end.X, _view.CenterOf("after").Y - 38)).Must().SequenceEqual(BothPages);
         _view.Window.RenderFrame().SaveForInspectionAs("The caption of code with an error in a view");
      }
   }

   public class where_the_pointer_already_is : In_a_view
   {
      readonly ViewInAWindow _view = Show("text\n\ntext\n\ntext");

      ///<summary>As an application does that shows something else while the pointer moves.</summary>
      void ShowTheDiagramOnceThePointerMoves()
      {
         _view.View.AddHandler(InputElement.PointerMovedEvent, ShowTheDiagram, RoutingStrategies.Tunnel);

         void ShowTheDiagram(object? sender, PointerEventArgs e)
         {
            _view.View.RemoveHandler(InputElement.PointerMovedEvent, ShowTheDiagram);
            _view.View.Markdown = ADiagram.Markdown;
         }
      }

      [XFOnUIThread] public void there_are_links_as_soon_as_it_is_shown()
      {
         ShowTheDiagramOnceThePointerMoves();
         TargetsWithThePointerAt(_view, new Point(60, 60)).Must().SequenceEqual(BothPages);
      }
   }

   public class while_the_pointer_stays_at_it : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawn(ADiagram.Description);
      readonly string _frameWithout;

      public while_the_pointer_stays_at_it()
      {
         _frameWithout = _view.Window.RenderFrame().Fingerprint;
         PointAtTheDiagram(_view);
      }

      static void PointAtTheDiagram(ViewInAWindow view) => view.Window.MoveThePointerTo(view.CenterOf(ADiagram.Description));

      [XFOnUIThread] public void in_a_theme_that_is_switched_to_they_look_as_in_a_view_that_was_in_it_from_the_start()
      {
         var dark = ShowDrawn(ADiagram.Description, ThemeVariant.Dark);
         PointAtTheDiagram(dark);
         TopLevel.GetTopLevel(_view.View)!.RequestedThemeVariant = ThemeVariant.Dark;
         _view.Window.RenderFramesUntil(() => _view.Window.RenderFrame().Fingerprint == dark.Window.RenderFrame().Fingerprint);
      }

      [XFOnUIThread] public void there_are_none_once_the_view_is_taken_out_of_the_window_and_put_back()
      {
         var place = _view.ScrollViewer;
         place.Content = null;
         place.Content = _view.View;
         _view.Window.RenderFrame().Fingerprint.Must().Be(_frameWithout);
      }

      [XFOnUIThread] public void they_look_as_before_once_the_view_was_hidden_also_when_its_text_had_another_size_meanwhile()
      {
         var before = _view.Window.RenderFrame().Fingerprint;
         var place = _view.ScrollViewer;
         place.IsVisible = false;
         _view.View.FontSize += 6;
         _view.Window.RenderFrame();
         _view.View.FontSize -= 6;
         place.IsVisible = true;
         _view.Window.RenderFrame();
         PointAtTheDiagram(_view);
         _view.Window.RenderFrame().Fingerprint.Must().Be(before);
      }
   }

   public class of_what_is_no_diagram : In_a_view
   {
      [XFOnUIThread] public void there_are_none_for_a_type_that_is_not_known() => TargetsOf(ADiagram.InMarkdown("someDiagram\n    text")).Must().BeEmpty();
      [XFOnUIThread] public void there_are_none_for_code_in_another_language() => TargetsOf(ADiagram.InMarkdown("classDiagram\n    text", "x")).Must().BeEmpty();
      [XFOnUIThread] public void there_are_none_for_a_block_that_no_fence_ends_yet() => TargetsOf("```mermaid\nclassDiagram\n    text").Must().BeEmpty();

      static IReadOnlyList<string> TargetsOf(string markdown)
      {
         var view = Show(markdown);
         return TargetsWithThePointerAt(view, view.CenterOf("text"));
      }
   }
}
