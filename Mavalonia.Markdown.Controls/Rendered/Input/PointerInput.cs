using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Input;

///<summary>What a person does with the pointer in a <see cref="RenderedMarkdownView"/>.</summary>
class PointerInput
{
   readonly RenderedMarkdownView _view;

   ///<summary>Goes on selecting, and scrolling, while the pointer is held still outside of what is seen.</summary>
   readonly DispatcherTimer _selecting = new() { Interval = TimeSpan.FromMilliseconds(30) };

   ///<summary>Whether the button that selects is pressed.</summary>
   bool _isPressed;

   ///<summary>Null when the button isn't pressed, or when it has become more than a click.</summary>
   Point? _pressedAt;

   ///<summary>Null when the button isn't pressed on a link or an image.</summary>
   PressOnALink? _pressedOnALink;

   ///<summary>Null when the button isn't pressed on the box of a task.</summary>
   TaskParagraph? _taskWhoseBoxIsPressed;

   ///<summary>Null when the button isn't pressed on a link in the caption of a diagram.</summary>
   CaptionLink? _pressedCaptionLink;

   Point _latestInTheWindow;

   internal PointerInput(RenderedMarkdownView view)
   {
      _view = view;
      _selecting.Tick += (_, _) => SelectUpTo(_latestInTheWindow);
   }

   internal void Press(PointerPressedEventArgs e)
   {
      if(_view.Shown is not {} selectable) return;

      switch(e.Properties.PointerUpdateKind)
      {
         case PointerUpdateKind.LeftButtonPressed when _view.TaskWhoseBoxIsAt(e.GetPosition(_view)) is {} task: PressTheBoxOf(task, e); break;
         case PointerUpdateKind.LeftButtonPressed when _view.CaptionLinkAt(e.GetPosition(_view)) is {} link: PressThe(link, e); break;
         case PointerUpdateKind.LeftButtonPressed: StartSelecting(selectable, e); break;
         case PointerUpdateKind.RightButtonPressed when !_isPressed: PutTheCaretWhereAMenuIsFor(selectable, e); break;
      }
   }

   ///<summary>The caret stays where it is, as a person who ticks a task isn't about to write there.</summary>
   void PressTheBoxOf(TaskParagraph task, PointerPressedEventArgs e)
   {
      PressWithoutMovingTheCaret(e);
      _taskWhoseBoxIsPressed = task;
   }

   ///<summary>The caret stays where it is, as the caption isn't of the text: code that a person is writing would be hidden if the caret left it.</summary>
   void PressThe(CaptionLink link, PointerPressedEventArgs e)
   {
      PressWithoutMovingTheCaret(e);
      _pressedCaptionLink = link;
   }

   void PressWithoutMovingTheCaret(PointerPressedEventArgs e)
   {
      e.Handled = true;
      _view.Focus(NavigationMethod.Pointer);
      e.Pointer.Capture(_view);
   }

   ///<summary>A menu is for what is selected where the pointer is, or else for that place.</summary>
   void PutTheCaretWhereAMenuIsFor(SelectableMarkdown selectable, PointerPressedEventArgs e)
   {
      _view.Focus(NavigationMethod.Pointer);

      var position = _view.Layout.PositionNearestTo(e.GetPosition(_view));
      if(selectable.Selection.Includes(position.Offset)) return;

      _view.SelectingStarts();
      selectable.MoveTo(position, extendSelection: false);
   }

   void StartSelecting(SelectableMarkdown selectable, PointerPressedEventArgs e)
   {
      var point = e.GetPosition(_view);

      e.Handled = true;
      _view.Focus(NavigationMethod.Pointer);
      e.Pointer.Capture(_view);
      _view.SelectingStarts();
      _isPressed = true;
      _pressedAt = point;
      _pressedOnALink = _view.TargetAt(point, e.KeyModifiers) is {} target ? new PressOnALink(point, target) : null;

      var position = _view.Layout.PositionNearestTo(point);
      switch(e.ClickCount)
      {
         case 2: selectable.SelectTheWordAt(_view.Layout.PositionOfTheObjectAt(point) ?? position); break; // The nearest position to the right half of an image or a drawn link is after it.
         case 3: selectable.SelectTheBlockAt(position); break;
         default: selectable.MoveTo(position, extendSelection: e.KeyModifiers.HasFlag(KeyModifiers.Shift)); break;
      }
   }

   internal void Move(PointerEventArgs e)
   {
      if(!_isPressed) _view.PointAt(e.GetPosition(_view), e.KeyModifiers);
      else if(!IsNoMoreThanAClick(e.GetPosition(_view))) SelectUpTo(e);
   }

   bool IsNoMoreThanAClick(Point point) => _pressedAt is {} pressed && point.IsWithinAClickOf(pressed);

   void SelectUpTo(PointerEventArgs e)
   {
      _pressedAt = null;
      _latestInTheWindow = e.GetPosition(TopLevel.GetTopLevel(_view));
      _selecting.Start();
      SelectUpTo(_latestInTheWindow);
   }

   void SelectUpTo(Point inTheWindow)
   {
      if(_view.Shown is not {} selectable || TopLevel.GetTopLevel(_view)?.TranslatePoint(inTheWindow, _view) is not {} point) return;

      var position = _view.Layout.PositionNearestTo(point);
      if(position.Offset == selectable.Selection.Caret) return;

      selectable.MoveTo(position, extendSelection: true);
      _view.BringTheCaretIntoView();
   }

   internal void Release(PointerReleasedEventArgs e)
   {
      var isAClick = IsAClick(e);
      var pressedOnALink = _pressedOnALink;
      var task = TaskWhoseBoxIsClickedBy(e);
      var captionLink = CaptionLinkClickedBy(e);

      e.Pointer.Capture(null);
      EndSelecting();
      if(task is not null) (_view.Shown as RenderedEditor)?.ToggleTask(task);
      else if(captionLink is not null) Click(captionLink, e);
      else if(isAClick) Click(e.GetPosition(_view), e.KeyModifiers, pressedOnALink);
   }

   ///<summary>A press and a release in the same place, with nothing selected by that.</summary>
   bool IsAClick(PointerReleasedEventArgs e) => e.InitialPressMouseButton == MouseButton.Left && _pressedAt is not null && _view.Shown?.Selection.IsEmpty == true;

   ///<summary>A link, or an image, is clicked when the button is pressed and released on it, and the view when it's pressed on neither.</summary>
   void Click(Point point, KeyModifiers modifiers, PressOnALink? pressedOnALink)
   {
      if(pressedOnALink is not {} press) _view.Click(point);
      else if(press.IsClickedBy(point, _view.TargetAt(point, modifiers))) _view.RaiseEvent(new LinkClickedEventArgs(press.Target, modifiers));
   }

   void Click(CaptionLink link, PointerReleasedEventArgs e)
   {
      switch(link)
      {
         case CaptionLink.Page page: _view.RaiseEvent(new LinkClickedEventArgs(page.Address, e.KeyModifiers)); break;
         case CaptionLink.Edit: _view.EditTheDiagramAt(e.GetPosition(_view)); break;
         case CaptionLink.Open: _view.OpenDiagramAt(e.GetPosition(_view)); break;
         default: throw new ArgumentOutOfRangeException(nameof(link), link, "A click on it does nothing.");
      }
   }

   ///<summary>A link in a caption is clicked when the button is pressed and released on it.</summary>
   CaptionLink? CaptionLinkClickedBy(PointerReleasedEventArgs e) =>
      e.InitialPressMouseButton == MouseButton.Left && _pressedCaptionLink is {} pressed && _view.CaptionLinkAt(e.GetPosition(_view)) == pressed ? pressed : null;

   ///<summary>A box is clicked when the button is pressed and released on it.</summary>
   TaskParagraph? TaskWhoseBoxIsClickedBy(PointerReleasedEventArgs e) =>
      e.InitialPressMouseButton == MouseButton.Left && _taskWhoseBoxIsPressed is {} pressed && _view.TaskWhoseBoxIsAt(e.GetPosition(_view)) == pressed ? pressed : null;

   internal void EndSelecting()
   {
      _taskWhoseBoxIsPressed = null;
      _pressedCaptionLink = null;
      _isPressed = false;
      _pressedAt = null;
      _pressedOnALink = null;
      _selecting.Stop();
   }
}
