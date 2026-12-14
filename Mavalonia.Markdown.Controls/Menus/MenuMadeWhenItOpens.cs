using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>A menu of a control whose items are made each time that it opens, for what is selected and pointed at then. It opens at the pointer, or, when it's opened with the keyboard, below the caret.</summary>
abstract class MenuMadeWhenItOpens : MenuFlyout
{
   readonly Control _control;

   ///<summary>Whether <see cref="CreatePresenter"/> has made the items, as it does just before the menu first opens: the application is told of each opening once.</summary>
   bool _itemsAreMadeForThisOpening;

   private protected MenuMadeWhenItOpens(Control control)
   {
      _control = control;
      _control.AddHandler(InputElement.ContextRequestedEvent, RememberWhereItIsRequested, RoutingStrategies.Tunnel); // Before it opens.

      Placement = PlacementMode.AnchorAndGravity;
      PlacementAnchor = PopupAnchor.TopLeft;
      PlacementGravity = PopupGravity.BottomRight;
      PlacementConstraintAdjustment = PopupPositionerConstraintAdjustment.SlideX | PopupPositionerConstraintAdjustment.SlideY;
   }

   ///<summary>Our items, in their sections, as the application is told of them.</summary>
   private protected abstract MenuOpeningEventArgs MakeOurItems();

   ///<summary>Just below the caret, from the corner of the control.</summary>
   private protected abstract Point PlaceBelowTheCaret { get; }

   ///<summary>Where the pointer requested the menu, from the corner of the control. Null when the keyboard did.</summary>
   private protected Point? RequestedAt { get; private set; }

   void RememberWhereItIsRequested(object? sender, ContextRequestedEventArgs request) => RequestedAt = request.TryGetPosition(_control, out var point) ? point : null;

   protected override Control CreatePresenter()
   {
      MakeItemsAnew(); // What is added to a menu that has had no items yet isn't seen by a presenter that was made before.
      _itemsAreMadeForThisOpening = true;
      return base.CreatePresenter();
   }

   protected override void OnOpening(CancelEventArgs args)
   {
      if(!_itemsAreMadeForThisOpening) MakeItemsAnew();
      _itemsAreMadeForThisOpening = false;
      (HorizontalOffset, VerticalOffset) = RequestedAt is null ? PlaceBelowTheCaret : default;
      base.OnOpening(args);
   }

   ///<summary>Makes our items, and has the application add its own.</summary>
   void MakeItemsAnew()
   {
      var menu = MakeOurItems();
      _control.RaiseEvent(menu);
      Items.Clear();
      foreach(var item in menu.Items) Items.Add(item);
   }
}
