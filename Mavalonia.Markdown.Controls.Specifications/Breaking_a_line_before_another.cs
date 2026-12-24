using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class Breaking_a_line_before_another
{
   readonly EditorInAWindow _editor = new("line1‸\nline2");
   readonly double _heightOfALine;
   readonly Rect _caretBefore;
   readonly Rect _caretAfter;

   public Breaking_a_line_before_another()
   {
      _editor.Window.RenderFrame();
      _caretBefore = _editor.Editor.CaretRectangle;
      _heightOfALine = TopOfTheLastLine() - _caretBefore.Top;

      _editor.Press(PhysicalKey.Enter, RawInputModifiers.Shift);
      _editor.Window.RenderFrame();
      _caretAfter = _editor.Editor.CaretRectangle;
   }

   double TopOfTheLastLine() => _editor.BoundsOf("line2")[0].Top;

   [XFOnUIThread] public void shows_the_caret_at_the_start_of_the_next_line() => _caretAfter.Must().Satisfy(it => Math.Abs(it.Top - _caretBefore.Top - _heightOfALine) < 0.01 && it.Left < _caretBefore.Left);
   [XFOnUIThread] public void moves_the_other_line_down_by_one_line() => (TopOfTheLastLine() - _caretBefore.Top).Must().Satisfy(it => Math.Abs(it - 2 * _heightOfALine) < 0.01);
   [XFOnUIThread] public void writes_what_is_typed_next_on_the_line_between_them() => _editor.Type("x").Markdown.Must().Be("line1\\\nx‸\\\nline2");

   public class and_switching_to_the_source : Breaking_a_line_before_another
   {
      public and_switching_to_the_source() => _editor.Editor.ShowsSource = true;

      [XFOnUIThread] public void leaves_the_caret_where_it_is() => _editor.Markdown.Must().Be("line1\\\n‸\\\nline2");

      public class and_back : and_switching_to_the_source
      {
         public and_back()
         {
            _editor.Editor.ShowsSource = false;
            _editor.Window.RenderFrame();
         }

         [XFOnUIThread] public void shows_the_caret_where_it_was() => _editor.Editor.CaretRectangle.Must().Be(_caretAfter);
      }
   }
}