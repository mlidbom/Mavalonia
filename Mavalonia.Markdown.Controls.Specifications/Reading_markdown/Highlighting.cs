using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

public class Highlighting
{
   const string Markdown = "# one two\n\na **two** b\n\n- three";
   readonly ViewInAWindow _view = new(Markdown);

   PlainTextRange RangeOf(string text) => _view.RangeOf(text);

   [XFOnUIThread] public void some_text_shows_it_otherwise()
   {
      var before = _view.Window.RenderFrame().Fingerprint;
      _view.View.Highlights = [new TextHighlight(RangeOf("two"), Brushes.Yellow)];
      _view.Window.RenderFrame().SaveForInspectionAs("A highlight");
      _view.Window.RenderFrame().Fingerprint.Must().NotBe(before);
   }

   [XFOnUIThread] public void nothing_any_more_shows_it_as_before()
   {
      var before = _view.Window.RenderFrame().Fingerprint;
      _view.View.Highlights = [new TextHighlight(RangeOf("two"), Brushes.Yellow)];
      _view.Window.RenderFrame();
      _view.View.Highlights = [];
      _view.Window.RenderFrame().Fingerprint.Must().Be(before);
   }

   [XFOnUIThread] public void null_as_a_binding_may_shows_it_as_before()
   {
      var before = _view.Window.RenderFrame().Fingerprint;
      _view.View.Highlights = null!;
      _view.Window.RenderFrame().Fingerprint.Must().Be(before);
   }

   [XFOnUIThread] public void what_is_beyond_the_text_shows_it_as_before()
   {
      var before = _view.Window.RenderFrame().Fingerprint;
      _view.View.Highlights = [new TextHighlight(new PlainTextRange(1000, 5), Brushes.Yellow), new TextHighlight(new PlainTextRange(-10, 5), Brushes.Yellow)];
      _view.Window.RenderFrame().Fingerprint.Must().Be(before);
   }

   [XFOnUIThread] public void set_anew_shows_the_new_ones()
   {
      _view.View.Highlights = [new TextHighlight(RangeOf("two"), Brushes.Yellow)];
      _view.Window.RenderFrame();
      _view.View.Highlights = [new TextHighlight(RangeOf("three"), Brushes.Yellow)];
      _view.Window.RenderFrame().Fingerprint.Must().Be(FrameOf(new ViewInAWindow(Markdown), "three"));
   }

   ///<summary>They are of the text that is there now: see <see cref="MarkdownView.Highlights"/>.</summary>
   [XFOnUIThread] public void over_markdown_set_anew_show_the_same_range_of_the_new_text()
   {
      _view.View.Highlights = [new TextHighlight(RangeOf("one"), Brushes.Yellow)];
      _view.Window.RenderFrame();
      _view.View.Markdown = Markdown.Replace("one", "six", StringComparison.Ordinal);
      _view.Window.RenderFrame().Fingerprint.Must().Be(FrameOf(new ViewInAWindow(_view.View.Markdown), "six"));
   }

   [XFOnUIThread] public void move_with_the_labels_of_links_set_after_them()
   {
      _view.View.Highlights = [new TextHighlight(RangeOf("three"), Brushes.Yellow)];
      _view.Window.RenderFrame();
      _view.View.Links = [new TextLink(RangeOf("one"), "x") { Label = "a long label" }];
      var labelledFirst = new ViewInAWindow(Markdown);
      labelledFirst.View.Links = [new TextLink(labelledFirst.RangeOf("one"), "x") { Label = "a long label" }];
      _view.Window.RenderFrame().Fingerprint.Must().Be(FrameOf(labelledFirst, "three"));
   }

   ///<summary>A frame of <paramref name="view"/> with <paramref name="highlighted"/> highlighted.</summary>
   static string FrameOf(ViewInAWindow view, string highlighted)
   {
      view.View.Highlights = [new TextHighlight(view.RangeOf(highlighted), Brushes.Yellow)];
      return view.Window.RenderFrame().Fingerprint;
   }

   [XFOnUIThread] public void the_same_text_twice_shows_the_last() => FrameWith(Brushes.Yellow, Brushes.Orange).Must().NotBe(FrameWith(Brushes.Orange, Brushes.Yellow));
   [XFOnUIThread] public void text_across_blocks_says_where_all_of_it_is() => _view.View.BoundsOf(RangeOf("two\na two b\nth")).Must().Satisfy(it => it.Count >= 3 && it.Zip(it.Skip(1)).All(pair => pair.First.Top <= pair.Second.Top));

   string FrameWith(params IBrush[] brushes)
   {
      _view.View.Highlights = [..brushes.Select(it => new TextHighlight(RangeOf("two"), it))];
      return _view.Window.RenderFrame().Fingerprint;
   }
}
