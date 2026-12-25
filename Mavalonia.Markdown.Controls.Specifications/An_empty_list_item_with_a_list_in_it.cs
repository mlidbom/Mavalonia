using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>It's shown as it is with text in it: its bullet on a line of its own, above the list in it.</summary>
public class An_empty_list_item_with_a_list_in_it
{
   readonly ViewInAWindow _withoutText = new("- a\n- \n  - b");
   readonly ViewInAWindow _withText = new("- a\n- x\n  - b");

   static Rect CaretIn(string markdown) => new EditorInAWindow(markdown).Editor.CaretRectangle;

   ///<summary>From the left edge of the window up to the text of the outer list, and down to where the inner list ends.</summary>
   PixelRect WhereTheBulletsOfTheOuterListAre => new(0, 0, (int)_withText.BoundsOf("a").Left, (int)_withText.BoundsOf("b").Bottom);

   [XFOnUIThread] public void has_the_same_bullet_as_with_text() =>
      _withoutText.Window.RenderFrame().PixelsThatDifferFrom(_withText.Window.RenderFrame(), WhereTheBulletsOfTheOuterListAre).Must().Satisfy(it => it.All(count => count == 0));

   [XFOnUIThread] public void has_the_list_in_it_where_that_is_with_text() => _withoutText.BoundsOf("b").Must().Be(_withText.BoundsOf("b"));
   [XFOnUIThread] public void has_the_caret_where_that_is_before_text() => CaretIn("- a\n- ‸\n  - b").Must().Be(CaretIn("- a\n- ‸x\n  - b"));
}
