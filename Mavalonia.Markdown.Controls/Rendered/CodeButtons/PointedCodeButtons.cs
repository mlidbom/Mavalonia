using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.CodeButtons;

///<summary>Shows what a person can do with the code that the pointer is at, in a view in which they edit: open it in a window, and choose the layout of a diff, which each has for itself there.<br/>
/// It's to the right of the code, as far as there's room there, or else over the upper right corner of it.</summary>
///<remarks>It covers the view, but the pointer hits it only on the buttons.</remarks>
sealed class PointedCodeButtons : Decorator
{
   ///<summary>That of the buttons from the code, and from the top of that.</summary>
   const double Distance = 4;

   ///<summary>That of the buttons from where the code can end at most: beside the scroll bar of a diff.</summary>
   const double DistanceFromRight = 14;

   readonly StackPanel _buttons = new() { Orientation = Orientation.Horizontal, Spacing = 4, IsVisible = false };
   readonly DiffLayoutSwitch _diffLayoutSwitch;
   readonly CodeButton _open;

   ///<summary>The code that the pointer is at. Null when it's at none, and while the buttons are hidden.</summary>
   PlacedCode? _pointed;

   ///<summary>See <see cref="HideUntilPointerMoves"/>.</summary>
   bool _isHiddenUntilPointerMoves;

   ///<param name="open">Opens code in a window.</param>
   ///<param name="onDiffLayoutChosen">Is given the layout that a person clicks, and the diff that it's for.</param>
   internal PointedCodeButtons(Action<CodeBlock> open, Action<CodeBlock, DiffLayout> onDiffLayoutChosen)
   {
      _buttons.Children.Add(_diffLayoutSwitch = new DiffLayoutSwitch(layout => onDiffLayoutChosen(_pointed!.Value.Block, layout)));
      _buttons.Children.Add(_open = CodeButton.CreateOpenButton(() => open(_pointed!.Value.Block)));
      Child = _buttons;
   }

   ///<summary>As the view does, whose points it has: Avalonia would show it as in a mirror where the direction is from right to left.</summary>
   protected override bool BypassFlowDirectionPolicies => true;

   ///<summary>To be done as the pointer moves in the view, before <see cref="PointAt"/>.</summary>
   internal void EndHiding() => _isHiddenUntilPointerMoves = false;

   ///<summary>To be done when a person types: the buttons would be over what they write.</summary>
   internal void HideUntilPointerMoves()
   {
      _isHiddenUntilPointerMoves = true;
      PointAtNothing();
   }

   ///<summary>To be done when the pointer is elsewhere in the view, or when what is there is laid out anew.</summary>
   ///<param name="code">The code that is there. Null when none is.</param>
   ///<param name="canOpen">Whether it can be opened in a window.</param>
   ///<param name="background">What is behind the buttons.</param>
   internal void PointAt(PlacedCode? code, bool canOpen, IBrush background)
   {
      if(code is not {} pointed || _isHiddenUntilPointerMoves)
      {
         PointAtNothing();
         return;
      }

      _pointed = pointed;
      _buttons.IsVisible = true;
      (_open.IsVisible, _open.Background) = (canOpen, background);
      _diffLayoutSwitch.ShowOrHide(pointed.DiffLayout, background);
      InvalidateArrange();
   }

   ///<summary>To be done when the pointer isn't over the view any more.</summary>
   internal void PointAtNothing()
   {
      _pointed = null;
      _buttons.IsVisible = false;
   }

   protected override Size ArrangeOverride(Size finalSize)
   {
      if(_pointed is {} pointed) _buttons.Arrange(new Rect(GetButtonsPosition(pointed.Bounds, finalSize.Width), _buttons.DesiredSize));
      return finalSize;
   }

   ///<param name="code">Where the code is.</param>
   ///<param name="width">How far to the right the code can go on at most.</param>
   Point GetButtonsPosition(Rect code, double width)
   {
      var rightmost = width - _buttons.DesiredSize.Width - DistanceFromRight;
      return new Point(Math.Max(code.Left, Math.Min(code.Right + Distance, rightmost)), code.Top + Distance);
   }
}
