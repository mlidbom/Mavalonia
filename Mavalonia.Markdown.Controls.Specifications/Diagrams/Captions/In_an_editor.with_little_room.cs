using Avalonia;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

public partial class In_an_editor
{
   void SetTheWidth(double width)
   {
      _editor.Editor.Width = width;
      _editor.Editor.Background = Brushes.White;
      _editor.Window.RenderFrame();
   }

   ///<summary>From <paramref name="top"/> to <paramref name="bottom"/> in the window, and as wide as the editor is inside its padding, but for the last pixels before that.</summary>
   Rect Inside(double top, double bottom)
   {
      var bounds = new Rect(_editor.Window.PointOf(_editor.Editor, default), _editor.Editor.Bounds.Size).Deflate(new Thickness(10, 0, 12, 0));
      return new Rect(bounds.Left, top, bounds.Width, bottom - top);
   }

   ///<summary>The links between <paramref name="top"/> and the text after the diagram, all of which are seen, as none reaches the edge of the editor.</summary>
   IReadOnlyList<ShownLink> LinksBelow(double top)
   {
      var area = Inside(top, TopOf("after"));
      var links = ShownLink.In(_editor, area.Inflate(new Thickness(0, 0, 12, 0)));
      links.Select(it => it.Bounds.Right < area.Right).Must().SequenceEqual([true, true]);
      return links;
   }

   ///<summary>How many pixels of <paramref name="area"/> of the window are others while the pointer is at <paramref name="point"/> than while it's at the text before the code.</summary>
   int PixelsThatChangeWithThePointerAt(Point point, Rect area)
   {
      _editor.Window.MoveThePointerTo(_editor.BoundsOf("before")[0].Center);
      var without = _editor.Window.RenderFrame();
      _editor.Window.MoveThePointerTo(point);
      return _editor.Window.RenderFrame().PixelsThatDifferFrom(without, PixelRect.FromRect(area, scale: 1)).Sum();
   }

   ///<summary>Types <paramref name="text"/>, which makes the code no diagram, at the end of its <paramref name="line"/>, and waits until what is in <paramref name="diagram"/> looks otherwise than before.</summary>
   void MakeItOutdated(string line, string text, Rect diagram)
   {
      _editor.Click(line).Press(PhysicalKey.End);
      _editor.Window.MoveThePointerTo(_editor.BoundsOf("before")[0].Center);
      var before = _editor.Window.RenderFrame();
      _editor.Type(text);
      _editor.Window.RenderFramesUntil(() => _editor.Window.RenderFrame().PixelsThatDifferFrom(before, PixelRect.FromRect(diagram, scale: 1)).Sum() > 100);
   }

   public class too_narrow_for_the_links_beside_one_another : In_an_editor
   {
      ///<summary>The room of the caption, on five lines, and the space before the text after it.</summary>
      const double HeightBelowTheDiagram = 127;

      too_narrow_for_the_links_beside_one_another(string code, Func<EditorInAWindow, bool> isShown) : base(code, isShown) => SetTheWidth(170);

      double BottomOfTheDiagram => TopOf("after") - HeightBelowTheDiagram;
      Point InTheDiagram => Inside(BottomOfTheDiagram - 20, BottomOfTheDiagram).Center;

      ///<summary>What can be read besides the caption: all that is above it.</summary>
      Rect AboveTheCaption => Inside(TopOf("before"), BottomOfTheDiagram);

      public class at_a_diagram : too_narrow_for_the_links_beside_one_another
      {
         public at_a_diagram() : base($"{ADiagram.Markdown[..^4]}‸\n```", it => IsADiagramBelow(it, LastLine)) {}

         [XFOnUIThread] public void they_are_below_the_diagram_one_below_the_other()
         {
            var links = LinksBelow(BottomOfTheDiagram);
            new { targets = string.Join(' ', links.OrderBy(it => it.Bounds.Top).Select(it => it.Target)), overlap = links[0].Bounds.Intersects(links[1].Bounds) }.Must().Be(new { targets = string.Join(' ', BothPages), overlap = false });
         }

         [XFOnUIThread] public void they_hide_nothing_and_move_nothing()
         {
            var after = TopOf("after");
            new
            {
               aboveThem = PixelsThatChangeWithThePointerAt(InTheDiagram, AboveTheCaption),
               inTheTextAfterThem = PixelsThatChangeWithThePointerAt(InTheDiagram, Inside(after, after + 40))
            }.Must().Be(new { aboveThem = 0, inTheTextAfterThem = 0 });
            _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram in a very narrow editor");
         }

         [XFOnUIThread] public void they_stay_while_the_pointer_goes_down_to_them()
         {
            var start = InTheDiagram;
            _editor.Window.MoveThePointerTo(start);
            var shown = _editor.Window.RenderFrame().Fingerprint;
            var others = 0;
            for(var y = start.Y; y < TopOf("after") - 18; y += 2)
            {
               _editor.Window.MoveThePointerTo(start.WithY(y));
               if(_editor.Window.RenderFrame().Fingerprint != shown) others++;
            }

            others.Must().Be(0);
         }

         [XFOnUIThread] public void once_it_is_outdated_they_are_where_they_were_and_the_error_is_read()
         {
            var (before, after) = (LinksBelow(BottomOfTheDiagram), TopOf("after"));
            MakeItOutdated("OrderLine", " *--", Inside(BottomOfTheDiagram - 100, BottomOfTheDiagram)); // A second arrow, with nothing between the two.
            new
            {
               links = string.Join(' ', LinksBelow(BottomOfTheDiagram)),
               after = TopOf("after"),
               hidden = PixelsThatChangeWithThePointerAt(InTheDiagram, AboveTheCaption)
            }.Must().Be(new { links = string.Join(' ', before), after, hidden = 0 });
            _editor.Window.RenderFrame().SaveForInspectionAs("The caption of an outdated diagram in a very narrow editor");
         }

         [XFOnUIThread] public void once_it_is_outdated_as_the_code_says_no_type_that_is_known_the_text_after_it_is_where_it_was()
         {
            var after = TopOf("after");
            MakeItOutdated("classDiagram", "s", Inside(BottomOfTheDiagram - 100, BottomOfTheDiagram));
            TopOf("after").Must().Be(after);
         }
      }

      public class at_code_with_an_error : too_narrow_for_the_links_beside_one_another
      {
         public at_code_with_an_error() : base(ADiagram.InMarkdown($"{ADiagram.DescriptionWithAnError}‸"), it => it.BoundsOf("after")[0].Top - it.BoundsOf("Total")[0].Top > 50) {}

         [XFOnUIThread] public void they_are_below_the_error_and_hide_nothing()
         {
            LinksBelow(BottomOfTheDiagram).Count.Must().Be(2);
            PixelsThatChangeWithThePointerAt(_editor.BoundsOf("Total")[0].Center, AboveTheCaption).Must().Be(0);
            _editor.Window.RenderFrame().SaveForInspectionAs("The caption of code with an error in a very narrow editor");
         }
      }
   }

   ///<summary>Which is far wider than the editor, so that the diagram is drawn small.</summary>
   public class where_the_boxes_of_the_diagram_are_in_one_row : In_an_editor
   {
      const string EndOfTheCode = "number 8]";

      where_the_boxes_of_the_diagram_are_in_one_row(double width) : base($"{ADiagram.MarkdownOfAWideOne[..^4]}‸\n```", it => it.BoundsOf("after")[0].Top - it.BoundsOf(EndOfTheCode)[0].Bottom > 50) => SetTheWidth(width);

      double TopOfTheDiagram => _editor.BoundsOf(EndOfTheCode)[0].Bottom + 12;

      ///<summary>Points in the upper part of the diagram, all the way from the left to the right.</summary>
      IReadOnlyList<Point> PointsInTheDiagram
      {
         get
         {
            var part = Inside(TopOfTheDiagram, TopOfTheDiagram + 10);
            return [..Enumerable.Range(0, (int)(part.Width / 10)).Select(it => new Point(part.Left + 5 + it * 10, part.Center.Y))];
         }
      }

      void AClickAnywhereOnItOpensIt()
      {
         var opened = new UnshownCodeWindows();
         _editor.Editor.ShowCodeWindow = opened.Add;
         var points = PointsInTheDiagram;
         foreach(var point in points)
         {
            _editor.Window.MoveThePointerTo(point);
            _editor.Window.Click(point);
         }

         new { opened = opened.All.Count, clickedLinks = _editor.LinkClicks.Count }.Must().Be(new { opened = points.Count, clickedLinks = 0 });
      }

      void ItIsSeenWithTheLinksBelowIt(double height, string name)
      {
         LinksBelow(TopOfTheDiagram + height).Count.Must().Be(2);
         PixelsThatChangeWithThePointerAt(PointsInTheDiagram[0], Inside(TopOf("before"), TopOfTheDiagram + height)).Must().Be(0);
         _editor.Window.RenderFrame().SaveForInspectionAs(name);
      }

      ///<summary>As in the box for a reply on a topic in Cloyt. Over the diagram, they would hide less than a quarter of it, but all of three boxes.</summary>
      public class in_an_editor_of_ordinary_width : where_the_boxes_of_the_diagram_are_in_one_row
      {
         public in_an_editor_of_ordinary_width() : base(690) {}

         [XFOnUIThread] public void a_click_anywhere_on_it_opens_it() => AClickAnywhereOnItOpensIt();
         [XFOnUIThread] public void it_is_seen_with_the_links_below_it() => ItIsSeenWithTheLinksBelowIt(height: 26, "The caption of a diagram of one row in an editor");
      }

      public class in_a_narrow_editor : where_the_boxes_of_the_diagram_are_in_one_row
      {
         public in_a_narrow_editor() : base(420) {}

         [XFOnUIThread] public void a_click_anywhere_on_it_opens_it() => AClickAnywhereOnItOpensIt();
         [XFOnUIThread] public void it_is_seen_with_the_links_below_it() => ItIsSeenWithTheLinksBelowIt(height: 18, "The caption of a small diagram in a narrow editor");
      }

      public class in_a_very_narrow_editor : where_the_boxes_of_the_diagram_are_in_one_row
      {
         public in_a_very_narrow_editor() : base(170) {}

         [XFOnUIThread] public void a_click_anywhere_on_it_opens_it() => AClickAnywhereOnItOpensIt();
         [XFOnUIThread] public void it_is_seen_with_the_links_below_it() => ItIsSeenWithTheLinksBelowIt(height: 12, "The caption of a small diagram in a very narrow editor");
      }
   }

   public class where_the_boxes_of_the_diagram_are_in_a_few_rows_and_drawn_small : In_an_editor
   {
      const string LastRow = "start --> box4x1 --> box4x2 --> box4x3 --> box4x4 --> box4x5";
      const double HeightOfTheDiagram = 135;

      static readonly string Description = $"flowchart LR\n    {string.Join("\n    ", Enumerable.Range(1, 4).Select(it => LastRow.Replace("box4", $"box{it}", StringComparison.Ordinal)))}";

      public where_the_boxes_of_the_diagram_are_in_a_few_rows_and_drawn_small() : base(ADiagram.InMarkdown($"{Description}‸"), it => it.BoundsOf("after")[0].Top - it.BoundsOf(LastRow)[0].Bottom > 150) => SetTheWidth(500);

      [XFOnUIThread] public void they_hide_none_of_the_first_row()
      {
         var top = _editor.BoundsOf(LastRow)[0].Bottom + 12;
         var diagram = Inside(top, top + HeightOfTheDiagram);
         LinksBelow(diagram.Bottom).Count.Must().Be(2);
         PixelsThatChangeWithThePointerAt(diagram.Center, diagram).Must().Be(0);
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a diagram of a few rows in an editor");
      }
   }

   ///<summary>As that of a long row of boxes is on a large screen.</summary>
   public class where_the_diagram_is_lower_than_they_are : In_an_editor
   {
      const string EndOfTheCode = "box80";

      static readonly string Description = $"flowchart LR\n    {string.Join(" --> ", Enumerable.Range(1, 80).Select(it => $"box{it}"))}";

      public where_the_diagram_is_lower_than_they_are() : base(ADiagram.InMarkdown($"{Description}‸"), it => it.BoundsOf("after")[0].Top - it.BoundsOf(EndOfTheCode)[0].Bottom > 30)
      {
         _editor.Editor.HorizontalAlignment = HorizontalAlignment.Left;
         SetTheWidth(1900);
      }

      [XFOnUIThread] public void they_are_below_it()
      {
         var top = _editor.BoundsOf(EndOfTheCode)[0].Bottom + 12;
         var after = TopOf("after");
         var diagram = Across(top, top + 14);
         new
         {
            onIt = PixelsThatChangeWithThePointerAt(diagram.Center, diagram),
            areBelowIt = PixelsThatChangeWithThePointerAt(diagram.Center, Across(after - 34, after - 14)) > 1000,
            onTheTextAfterIt = PixelsThatChangeWithThePointerAt(diagram.Center, Across(after, after + 20))
         }.Must().Be(new { onIt = 0, areBelowIt = true, onTheTextAfterIt = 0 });
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a low diagram in a wide editor");
      }
   }

   public class of_a_small_diagram : In_an_editor
   {
      const string EndOfTheCode = "a --> b";
      const double WidthOfTheDiagram = 200;

      public of_a_small_diagram() : base($"{ADiagram.InMarkdown($"flowchart LR\n    {EndOfTheCode}‸")}", it => it.BoundsOf("after")[0].Top - it.BoundsOf(EndOfTheCode)[0].Bottom > 80) {}

      ///<summary>The upper part of the diagram, and what is beside that.</summary>
      Rect UpperPart => Inside(_editor.BoundsOf(EndOfTheCode)[0].Bottom + 12, _editor.BoundsOf(EndOfTheCode)[0].Bottom + 50);

      Rect UpperPartOfTheDiagram => UpperPart.WithWidth(WidthOfTheDiagram);

      [XFOnUIThread] public void where_there_is_room_beside_it_they_are_there_and_hide_nothing_of_it()
      {
         var links = ShownLink.In(_editor, UpperPart);
         new
         {
            areBesideIt = links.Count(it => it.Bounds.Left > UpperPartOfTheDiagram.Right),
            hidden = PixelsThatChangeWithThePointerAt(UpperPartOfTheDiagram.Center, UpperPartOfTheDiagram)
         }.Must().Be(new { areBesideIt = 2, hidden = 0 });
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a small diagram in an editor");
      }

      [XFOnUIThread] public void where_there_is_none_they_are_below_it_also_once_it_is_outdated_so_that_the_text_after_it_does_not_move()
      {
         SetTheWidth(420);
         var (links, after) = (LinksBelow(UpperPart.Bottom), TopOf("after"));
         MakeItOutdated(EndOfTheCode, " &", UpperPartOfTheDiagram); // With nothing after it.
         new { links = string.Join(' ', LinksBelow(UpperPart.Bottom)), after = TopOf("after") }.Must().Be(new { links = string.Join(' ', links), after });
         _editor.Window.RenderFrame().SaveForInspectionAs("The caption of a small outdated diagram in a narrow editor");
      }
   }
}
