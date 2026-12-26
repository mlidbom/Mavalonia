using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.Popups;

///<summary>Shows something beside a place in the text of an editor's view: below it, or above it where there's no room for it below. A click anywhere else closes it, and does what it does otherwise too.</summary>
///<remarks>
/// It follows the place as that moves, such as when the text is scrolled or the editor is made higher, and closes when the place is out of sight.<br/>
/// The keys that are pressed in it, and all other events, go to nobody else. The editor is the popup's logical parent, which gives it the looks of the editor, and not its visual parent, which would get the events too, with all that that is in.
///</remarks>
sealed class PopupBesideTheText
{
   const double DistanceFromTheText = 3;

   readonly MarkdownEditor _editor;
   readonly Popup _popup;
   readonly TopLevel _window;
   readonly Control _view;
   readonly Func<Rect> _place;

   ///<summary>Give what is shown the font of the editor, as the theme has another for popups. The editor keeps what is shown alive by them. Empty while it's closed.</summary>
   IReadOnlyList<IDisposable> _bindingsToTheFont = [];

   ///<param name="editor">The editor.</param>
   ///<param name="view">The view of it that shows the text.</param>
   ///<param name="place">The place in the text, from the corner of the view.</param>
   ///<param name="shown">What to show.</param>
   internal PopupBesideTheText(MarkdownEditor editor, Control view, Func<Rect> place, Control shown)
   {
      _editor = editor;
      _view = view;
      _place = place;
      _window = TopLevel.GetTopLevel(view)!;
      _popup = new Popup
      {
         Child = shown,
         PlacementTarget = _window,
         Placement = PlacementMode.AnchorAndGravity,
         PlacementAnchor = PopupAnchor.BottomLeft,
         PlacementGravity = PopupGravity.BottomRight,
         PlacementConstraintAdjustment = PopupPositionerConstraintAdjustment.SlideX | PopupPositionerConstraintAdjustment.SlideY,
         IsLightDismissEnabled = true,
         OverlayDismissEventPassThrough = true
      };
      _popup.Closed += (_, _) => LetGo();
   }

   ///<summary>Tells that it's closed, whoever closed it.</summary>
   internal event Action? Closed;

   ///<summary>Whether it's above the place rather than below it. Only while it's open.</summary>
   internal bool IsAbove { get; private set; }

   internal void Open()
   {
      ((ISetLogicalParent)_popup).SetParent(_editor);
      _bindingsToTheFont = [BindToTheEditor(TextElement.FontFamilyProperty), BindToTheEditor(TextElement.FontSizeProperty)];
      _popup.PlacementRect = PlaceInTheWindow;
      _popup.Open();
      if(!HasRoomBelow) GoAbove();
      _view.LayoutUpdated += FollowThePlace;
   }

   IDisposable BindToTheEditor<TValue>(AvaloniaProperty<TValue> property) => _popup.Child!.Bind(property, _editor.GetObservable(property));

   internal void Close() => _popup.Close();

   ///<summary>Of the view and the editor, which live on.</summary>
   void LetGo()
   {
      _view.LayoutUpdated -= FollowThePlace;
      foreach(var binding in _bindingsToTheFont) binding.Dispose();
      _bindingsToTheFont = [];
      ((ISetLogicalParent)_popup).SetParent(null);
      _popup.Child = null;
      Closed?.Invoke();
   }

   ///<summary>With the <see cref="DistanceFromTheText"/> above it and below it.</summary>
   Rect PlaceInTheWindow => PlaceIn(_window).Inflate(new Thickness(0, DistanceFromTheText));

   bool IsThePlaceInSight => _view.FindAncestorOfType<ScrollViewer>() is not {} scroller || new Rect(scroller.Bounds.Size).Intersects(PlaceIn(scroller));

   Rect PlaceIn(Visual surroundings) => _place().Translate(_view.TranslatePoint(default, surroundings)!.Value);

   void FollowThePlace(object? sender, EventArgs e)
   {
      if(IsThePlaceInSight) _popup.PlacementRect = PlaceInTheWindow;
      else Close();
   }

   ///<summary>Stays there when what is shown gets lower, rather than jumping back over the text.</summary>
   void GoAbove()
   {
      IsAbove = true;
      _popup.PlacementGravity = PopupGravity.TopRight; // Before the anchor: only a change of that places the popup anew.
      _popup.PlacementAnchor = PopupAnchor.TopLeft;
   }

   bool HasRoomBelow => _popup.Child!.Bounds.Height <= RoomBelow;

   ///<summary>Up to the bottom of what the popup can't go out of: the window that it's drawn in, or the screen, where it's a window of its own.</summary>
   double RoomBelow => _popup.IsUsingOverlayLayer ? RoomBelowInTheWindow : RoomBelowOnTheScreen;

   double RoomBelowInTheWindow => _window.ClientSize.Height - PlaceInTheWindow.Bottom;

   double RoomBelowOnTheScreen
   {
      get
      {
         var bottom = _window.PointToScreen(PlaceInTheWindow.BottomLeft);
         return _window.Screens?.ScreenFromPoint(bottom) is {} screen ? (screen.WorkingArea.Bottom - bottom.Y) / _window.RenderScaling : double.PositiveInfinity;
      }
   }
}
