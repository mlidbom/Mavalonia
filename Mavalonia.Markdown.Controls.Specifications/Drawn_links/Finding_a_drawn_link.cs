using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.The_find_bar;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>It's found by the text that the markdown has for it, and is a match as a whole.</summary>
public class Finding_a_drawn_link
{
   static EditorWithAFindBar EditorOf(string markdown) => new(markdown) { Editor = { DrawLink = new DrawingApplication().Draw } };

   [XFOnUIThread] public void by_some_of_its_text_selects_all_of_it() => EditorOf("‸a [clean up books](chip:i) b").Find("up").Markdown.Must().Be("a ⟦[clean up books](chip:i)⟧ b");
   [XFOnUIThread] public void by_its_text_and_what_is_before_it_selects_both() => EditorOf("‸see a [clean up](chip:i) b").Find("a clean").Markdown.Must().Be("see ⟦a [clean up](chip:i)⟧ b");
   [XFOnUIThread] public void counts_one_that_has_the_text_twice_once() => EditorOf("‸up [up up](chip:i) up").Find("up").Says.Must().Be("1 of 3");
   [XFOnUIThread] public void finds_text_after_it_where_that_is() => EditorOf("‸[a long text](chip:i) [another](chip:j) b\n\nc [d](chip:i) e").Find("e").Press(PhysicalKey.Enter, times: 2).Markdown.Must().Be("[a long text](chip:i) [another](chip:j) b\n\nc [d](chip:i) ⟦e⟧");
   [XFOnUIThread] public void looks_for_the_text_of_the_one_that_is_selected() => EditorOf("clean up ⟦[clean up](chip:i)⟧").PressCtrlF().State.TextToFind.Must().Be("clean up");
   [XFOnUIThread] public void does_not_find_it_by_where_it_leads() => EditorOf("‸a [b](chip:i)").Find("chip").Says.Must().Be("No matches");

   public class by_an_application : Finding_a_drawn_link
   {
      readonly EditorWithDrawnLinks _editor = new("‸a [b **c**](chip:i) d\n\n[e](chip:j) f [g](h)");

      PlainText PlainText => _editor.Editor.PlainText;

      [XFOnUIThread] public void searches_the_same_text_as_when_none_is_drawn() => PlainText.Value.Must().Be("a b c d\ne f g");
      [XFOnUIThread] public void gets_all_markup_of_the_link_as_the_source_of_some_of_its_text() => PlainText.SourceOf(new PlainTextRange(4, 1)).Must().Be(_editor.InAWindow.RangeOf("[b **c**](chip:i)"));
      [XFOnUIThread] public void gets_the_source_of_what_is_after_it() => PlainText.SourceOf(new PlainTextRange(10, 1)).Must().Be(_editor.InAWindow.RangeOf("f"));
      [XFOnUIThread] public void gets_an_empty_source_of_an_empty_range_after_it() => PlainText.SourceOf(new PlainTextRange(6, 0)).Must().Be(new SourceRange(20, 20));
      [XFOnUIThread] public void gets_the_range_of_the_text_of_each_link() => PlainText.Links.Select(it => (PlainText.Value.Substring(it.Range.Start, it.Range.Length), it.Link.Target)).Must().SequenceEqual([("b c", "chip:i"), ("e", "chip:j"), ("g", "h")]);
      [XFOnUIThread] public void gets_the_range_of_a_part_of_a_block() => PlainText.RangeOf(PlainText.PartsOf(new PlainTextRange(10, 1)).Single()).Must().Be(new PlainTextRange(10, 1));
   }

   public class that_is_highlighted : Finding_a_drawn_link
   {
      const string Link = "[b](chip:i)";
      static readonly IBrush SeenThrough = new SolidColorBrush(Colors.Red, 0.5);

      static RenderedFrame FrameOf(IBrush highlight)
      {
         var editor = new EditorWithDrawnLinks($"a {Link} c‸");
         editor.Editor.Highlights = [new SourceHighlight(editor.InAWindow.RangeOf(Link), highlight)];
         return editor.Window.RenderFrame();
      }

      static PixelRect Chip
      {
         get
         {
            var editor = new EditorWithDrawnLinks($"a {Link} c‸");
            var line = editor.BoundsOf(Link);
            return new PixelRect((int)Math.Ceiling(line.Left), (int)Math.Ceiling(line.Top) + 1, (int)ChipInOneColour.Width - 1, (int)ChipInOneColour.Height - 2);
         }
      }

      static int PixelsWithTheHighlightIn(PixelRect area, IBrush? highlight = null) => FrameOf(highlight ?? Brushes.Red).PixelsThatDifferFrom(FrameOf(Brushes.Transparent), area).Sum();

      [XFOnUIThread] public void is_seen_as_it_is() => PixelsWithTheHighlightIn(Chip).Must().Be(0);
      [XFOnUIThread] public void has_the_highlight_on_its_left() => PixelsWithTheHighlightIn(new PixelRect(Chip.X - 2, Chip.Y + 3, 1, 8)).Must().Be(8);
      [XFOnUIThread] public void has_the_highlight_on_its_right() => PixelsWithTheHighlightIn(new PixelRect(Chip.Right + 2, Chip.Y + 3, 1, 8)).Must().Be(8);
      [XFOnUIThread] public void has_the_highlight_below_it() => PixelsWithTheHighlightIn(new PixelRect(Chip.X + 5, Chip.Bottom + 2, 40, 1)).Must().Be(40);

      [XFOnUIThread] public void has_the_highlight_of_the_same_colour_all_around_it_when_it_is_seen_through()
      {
         var (highlighted, without) = (FrameOf(SeenThrough), FrameOf(Brushes.Transparent));
         var below = highlighted.DifferencesFrom(without, new PixelRect(Chip.X + 5, Chip.Bottom + 2, 40, 1)).Single();
         below.Distinct().Must().HaveCount(1);
      }
   }
}
