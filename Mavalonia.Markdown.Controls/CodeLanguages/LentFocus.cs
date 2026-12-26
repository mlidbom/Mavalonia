using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>
/// Has a view of an editor lend the keyboard focus to a box of the editor's own without the application noticing: to it, the view has it until it goes to something else.<br/>
/// So what the application does when the editor loses the focus isn't done when it's only the box that gets it.
///</summary>
///<remarks><see cref="InputElement.IsKeyboardFocusWithin"/> of the editor is false meanwhile all the same: only Avalonia can set it.</remarks>
sealed class LentFocus
{
   readonly Control _view;
   readonly Control _box;

   internal LentFocus(Control view, Control box)
   {
      _view = view;
      _box = box;
      _view.AddHandler(InputElement.LosingFocusEvent, HideThatItGoesToTheBox);
      _view.AddHandler(InputElement.LostFocusEvent, HideThatItGoesToTheBox);
      _view.AddHandler(InputElement.GettingFocusEvent, HideThatItComesFromTheBox);
      _view.AddHandler(InputElement.GotFocusEvent, HideThatItComesFromTheBox);
      _box.AddHandler(InputElement.LostFocusEvent, TellWhereItGoes);
   }

   ///<summary>Tells that the focus has gone from the box, back to the view or to something else.</summary>
   internal event Action? LeftTheBox;

   ///<summary>To be done once the box is closed: from then on, the application is told all.</summary>
   internal void End()
   {
      _view.RemoveHandler(InputElement.LosingFocusEvent, HideThatItGoesToTheBox);
      _view.RemoveHandler(InputElement.LostFocusEvent, HideThatItGoesToTheBox);
      _view.RemoveHandler(InputElement.GettingFocusEvent, HideThatItComesFromTheBox);
      _view.RemoveHandler(InputElement.GotFocusEvent, HideThatItComesFromTheBox);
      _box.RemoveHandler(InputElement.LostFocusEvent, TellWhereItGoes);
   }

   void HideThatItGoesToTheBox(object? sender, FocusChangingEventArgs e) => Hide(e, other: e.NewFocusedElement);
   void HideThatItGoesToTheBox(object? sender, FocusChangedEventArgs e) => Hide(e, other: e.NewFocusedElement);
   void HideThatItComesFromTheBox(object? sender, FocusChangingEventArgs e) => Hide(e, other: e.OldFocusedElement);

   void HideThatItComesFromTheBox(object? sender, FocusChangedEventArgs e)
   {
      Hide(e, other: e.OldFocusedElement);
      if(e.Handled) LeftTheBox?.Invoke();
   }

   void Hide(RoutedEventArgs e, IInputElement? other)
   {
      if(IsOfTheBox(other)) e.Handled = true;
   }

   bool IsOfTheBox(IInputElement? element) => element is Visual control && _box.IsVisualAncestorOf(control);

   void TellWhereItGoes(object? sender, FocusChangedEventArgs e)
   {
      if(e.NewFocusedElement == _view || IsOfTheBox(e.NewFocusedElement)) return;

      TellThatTheViewLosesItTo(e);
      LeftTheBox?.Invoke();
   }

   ///<summary>The application wasn't told when the box got it.</summary>
   void TellThatTheViewLosesItTo(FocusChangedEventArgs next) => _view.RaiseEvent(new FocusChangedEventArgs(InputElement.LostFocusEvent)
   {
      OldFocusedElement = _view,
      NewFocusedElement = next.NewFocusedElement,
      NavigationMethod = next.NavigationMethod,
      KeyModifiers = next.KeyModifiers
   });
}
