using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code;

///<summary>A view that is as wide as it asks to be, with text so small that Copy and Open are wider than all that it shows.</summary>
public class The_room_for_the_buttons_in_a_view
{
   const string Region = ACodeFile.InclusionOfTheRegion;
   const string MissingRegion = "[!code-csharp[](shop.cs#x)]";

   ///<summary>Below where a view's first block starts, and above where that starts with room for the buttons above it.</summary>
   const double BetweenTheTopsWithRoomAndWithout = 20;

   readonly ViewInAWindow _withCode = Show(Region);
   readonly ViewInAWindow _withWhyThereIsNone = Show(MissingRegion);

   static ViewInAWindow Show(string line)
   {
      var view = new ViewInAWindow(line) { View = { HorizontalAlignment = HorizontalAlignment.Left, FontSize = 4, CodeFiles = ACodeFile.InMemory } };
      view.View.OpenCodeBlockRequested += Open;
      view.Window.RenderFrame();
      return view;
   }

   static void Open(object? sender, OpenCodeBlockRequestedEventArgs request) {}

   static (double Width, int Buttons) WithThePointerOver(string line, ViewInAWindow view)
   {
      view.Window.MoveThePointerTo(view.CenterOf(line));
      view.Window.RenderFrame();
      return (view.View.Bounds.Width, view.View.GetVisualDescendants().OfType<Button>().Count(it => it.IsEffectivelyVisible));
   }

   static double RightOfTheText(string line, ViewInAWindow view) => view.View.BoundsOf(view.RangeOf(line)).Max(it => it.Right);

   [XFOnUIThread] public void is_as_wide_with_the_pointer_over_the_code_as_without()
   {
      var without = _withCode.View.Bounds.Width;
      WithThePointerOver(Region, _withCode).Must().Be((without, 2));
   }

   [XFOnUIThread] public void is_to_the_right_of_the_code_and_above_it()
   {
      _withCode.View.Bounds.Width.Must().BeGreaterThan(RightOfTheText(Region, _withCode) + 40);
      _withCode.BoundsOf(Region).Top.Must().BeGreaterThan(BetweenTheTopsWithRoomAndWithout);
   }

   [XFOnUIThread] public void is_not_there_for_a_block_that_says_why_there_is_no_code()
   {
      _withWhyThereIsNone.View.Bounds.Width.Must().BeLessThan(RightOfTheText(MissingRegion, _withWhyThereIsNone) + 20);
      _withWhyThereIsNone.BoundsOf(MissingRegion).Top.Must().BeLessThan(BetweenTheTopsWithRoomAndWithout);
   }

   [XFOnUIThread] public void is_not_there_with_the_pointer_over_such_a_block_either_which_has_no_buttons()
   {
      var without = _withWhyThereIsNone.View.Bounds.Width;
      WithThePointerOver(MissingRegion, _withWhyThereIsNone).Must().Be((without, 0));
   }
}
