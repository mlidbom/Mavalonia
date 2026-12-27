using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

public class An_image_that_is_shown
{
   const string Image = "![b](c.png)";

   [XFOnUIThread] public void is_as_wide_as_it_is() => new EditorWithImages("a ![b](c.png) d‸").BoundsOf(Image).Width.Must().Be(EditorWithImages.Width);
   [XFOnUIThread] public void makes_its_line_as_high_as_it_needs() => new EditorWithImages("a ![b](c.png) d‸").BoundsOf(Image).Height.Must().BeGreaterThan(EditorWithImages.Height - 1);
   [XFOnUIThread] public void is_no_wider_than_the_view() => new EditorWithImages("![b](wide.png)‸").BoundsOf("![b](wide.png)").Width.Must().Satisfy(it => it is > 700 and <= 780);
   ///<summary>Whatever the width is rounded to.</summary>
   [XFOnUIThread] public void at_the_end_has_no_empty_line_below_it_at_any_width()
   {
      var editor = new EditorWithImages("![b](wide.png)‸").InAWindow.RenderedView;
      WidthsWithAnEmptyLineBelowTheImageIn(editor).Must().BeEmpty();
   }

   [XFOnUIThread] public async Task at_the_end_has_no_empty_line_below_it_at_any_width_in_a_view()
   {
      var view = new MarkdownView { Markdown = "![b](wide.png)", Padding = new Thickness(10), LoadImage = EditorWithImages.LoadUnlessMissing };
      new HeadlessWindow(view).RenderFrame();
      await Task.Delay(20);
      WidthsWithAnEmptyLineBelowTheImageIn(view).Must().BeEmpty();
   }

   ///<summary>The image is five times as wide as it's high, and there is less room below it than a line of text needs.</summary>
   static IReadOnlyList<int> WidthsWithAnEmptyLineBelowTheImageIn(RenderedMarkdownView view)
   {
      return [..Enumerable.Range(200, 800).Where(it => HeightAt(it) - ((it - 20) / 5.0 + 20) > 10)];

      double HeightAt(int width)
      {
         view.Measure(new Size(width, double.PositiveInfinity));
         return view.DesiredSize.Height;
      }
   }

   [XFOnUIThread] public void is_seen() => new EditorWithImages("a ![b](c.png) d\n\n- ![b](c.png)\n- [ ] e\n\n| A | B |\n|---|---|\n| ![b](c.png) f | ⟦g ![b](c.png) h⟧ |\n\n![i](missing.png)").Window.RenderFrame().SaveForInspectionAs("Images in the editor");

   ///<summary>How far to the right of the caret before the image, which the documents start with, the caret after it is.</summary>
   static double DistanceBetweenTheCaretsBeside(string markdownThatStartsWithTheImage)
   {
      var editor = new EditorWithImages(markdownThatStartsWithTheImage);
      return CaretAfter(PhysicalKey.ArrowRight) - CaretAfter(PhysicalKey.ArrowLeft);

      double CaretAfter(PhysicalKey key) => editor.Press(key).Editor.CaretRectangle.Left;
   }

   [XFOnUIThread] public void has_the_caret_after_it_on_its_right() => DistanceBetweenTheCaretsBeside("‸![b](c.png) d").Must().Be(EditorWithImages.Width);
   [XFOnUIThread] public void at_the_end_has_the_caret_after_it_on_its_right() => DistanceBetweenTheCaretsBeside("‸![b](c.png)").Must().Be(EditorWithImages.Width);
   [XFOnUIThread] public void before_a_line_break_has_the_caret_after_it_on_its_right() => DistanceBetweenTheCaretsBeside("‸![b](c.png)\\\nd").Must().Be(EditorWithImages.Width);
   [XFOnUIThread] public void before_another_image_has_the_caret_after_it_on_its_right() => DistanceBetweenTheCaretsBeside("‸![b](c.png)![d](e.png)").Must().Be(EditorWithImages.Width);
   [XFOnUIThread] public void in_a_cell_has_the_caret_after_it_on_its_right() => DistanceBetweenTheCaretsBeside("| ‸![b](c.png) |\n|---|").Must().Be(EditorWithImages.Width);

   public class and_is_clicked : An_image_that_is_shown
   {
      readonly EditorWithImages _editor = new("a ![b](c.png) d‸");

      [XFOnUIThread] public void on_its_left_puts_the_caret_before_it() => _editor.Click(Image).Markdown.Must().Be("a ‸![b](c.png) d");
      [XFOnUIThread] public void on_its_right_puts_the_caret_after_it() => _editor.Click(Image, onTheRight: true).Markdown.Must().Be("a ![b](c.png)‸ d");
      [XFOnUIThread] public void tells_the_application_its_address() => _editor.Click(Image).InAWindow.ClickedLinks.Must().SequenceEqual(["c.png"]);
      [XFOnUIThread] public void tells_that_Ctrl_is_pressed() => _editor.Click(Image, modifiers: RawInputModifiers.Control).InAWindow.LinkClicks.Single().KeyModifiers.Must().Be(KeyModifiers.Control);
      [XFOnUIThread] public void twice_on_its_left_selects_it() => _editor.Click(Image, times: 2).Markdown.Must().Be("a ⟦![b](c.png)⟧ d");
      [XFOnUIThread] public void twice_on_its_right_selects_it() => _editor.Click(Image, onTheRight: true, times: 2).Markdown.Must().Be("a ⟦![b](c.png)⟧ d");
      [XFOnUIThread] public void in_a_link_tells_where_the_link_leads() => new EditorWithImages("[![b](c.png)](d) e‸").Click(Image).InAWindow.ClickedLinks.Must().SequenceEqual(["d"]);
   }

   [XFOnUIThread] public void as_its_markup_since_there_is_none_tells_nothing_when_it_is_clicked() => new EditorWithImages("a ![b](missing.png) d‸").Click("![b](missing.png)").InAWindow.ClickedLinks.Must().BeEmpty();

   public class and_selected : An_image_that_is_shown
   {
      static readonly IBrush Opaque = Brushes.Green;

      static RenderedFrame FrameOf(string markdown, IBrush? selectionBrush = null, IBrush? picture = null)
      {
         var editor = new EditorWithImages(markdown, load: _ => Task.FromResult<IImage?>(new PictureInOneColour(picture ?? Brushes.Orange)));
         if(selectionBrush is not null) editor.InAWindow.RenderedView.SelectionBrush = selectionBrush;
         return editor.Window.RenderFrame();
      }

      ///<summary>The middle of the image, which is at the start of the first line.</summary>
      static readonly PixelRect MiddleOfTheImage = new(20, 20, 40, 20);

      static int PixelsThatDiffer(RenderedFrame one, RenderedFrame another) => one.PixelsThatDifferFrom(another, MiddleOfTheImage).Sum();

      [XFOnUIThread] public void looks_otherwise_all_over_than_when_it_is_not() => PixelsThatDiffer(FrameOf("⟦![b](c.png)⟧ d"), FrameOf("![b](c.png) d‸")).Must().Be(40 * 20);
      [XFOnUIThread] public void is_seen_through_a_colour_of_the_selection_that_is_opaque() => PixelsThatDiffer(FrameOf("⟦![b](c.png)⟧ d", Opaque), FrameOf("⟦![b](c.png)⟧ d", Opaque, Brushes.Blue)).Must().Be(40 * 20);
      [XFOnUIThread] public void beside_it_alone_leaves_it_as_it_is() => PixelsThatDiffer(FrameOf("![b](c.png)⟦ d⟧"), FrameOf("![b](c.png) d‸")).Must().Be(0);

      [XFOnUIThread] public async Task in_a_view_looks_otherwise_all_over_than_when_it_is_not()
      {
         var view = new MarkdownView { Markdown = "![b](c.png) d", Padding = new Thickness(10), LoadImage = _ => Task.FromResult<IImage?>(new PictureInOneColour(Brushes.Orange)) };
         var window = new HeadlessWindow(new ScrollViewer { Content = view });
         window.RenderFrame();
         await Task.Delay(20);
         var notSelected = window.RenderFrame();
         view.SelectAll();
         PixelsThatDiffer(window.RenderFrame(), notSelected).Must().Be(40 * 20);
      }
   }
}
