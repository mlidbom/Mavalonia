using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>A menu that opens with a corner of it at a point of its control, and in which a <see cref="MenuCommand"/> can be chosen by its <see cref="MenuCommand.Mnemonic"/>.</summary>
abstract class PointAnchoredMenu : MenuFlyout
{
   private protected PointAnchoredMenu()
   {
      Placement = PlacementMode.AnchorAndGravity;
      PlacementAnchor = PopupAnchor.TopLeft;
      PlacementGravity = PopupGravity.BottomRight;
      PlacementConstraintAdjustment = PopupPositionerConstraintAdjustment.SlideX | PopupPositionerConstraintAdjustment.SlideY;
   }

   ///<summary>Where the corner is to be, from that of the control.</summary>
   private protected Point Corner { set => (HorizontalOffset, VerticalOffset) = value; }

   protected override Control CreatePresenter()
   {
      var presenter = base.CreatePresenter();
      presenter.KeyDown += ChooseByMnemonic;
      return presenter;
   }

   ///<summary>Does what a click on the item does, and closes the menu.</summary>
   void ChooseByMnemonic(object? sender, KeyEventArgs e)
   {
      if(Items.OfType<MenuCommand>().FirstOrDefault(it => it.IsChosenBy(e)) is not {} chosen) return;

      e.Handled = true;
      chosen.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
      Hide();
   }
}
