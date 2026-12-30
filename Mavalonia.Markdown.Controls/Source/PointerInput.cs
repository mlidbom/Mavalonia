using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaEdit;
using AvaloniaEdit.Rendering;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>What a person does with the pointer in the source view of a <see cref="MarkdownEditor"/>, other than what any <see cref="TextEditor"/> does.</summary>
class PointerInput
{
   readonly MarkdownEditor _editor;
   readonly TextEditor _view;

   ///<summary>Null when what has been pressed doesn't start a click on a link.</summary>
   PressOnALink? _pressedOnALink;

   internal PointerInput(MarkdownEditor editor, TextEditor view)
   {
      _editor = editor;
      _view = view;
      view.AddHandler(InputElement.PointerPressedEvent, Press, RoutingStrategies.Tunnel);
      view.AddHandler(InputElement.PointerReleasedEvent, Release, RoutingStrategies.Bubble, handledEventsToo: true);
      view.AddHandler(VisualLineLinkText.OpenUriEvent, (_, open) => open.Handled = true); // Otherwise the window would have the URL opened.
   }

   void Press(object? sender, PointerPressedEventArgs e)
   {
      var pressed = e.Properties.PointerUpdateKind;
      var selectsMore = e.ClickCount > 1 || e.KeyModifiers.HasFlag(KeyModifiers.Shift);

      _pressedOnALink = pressed == PointerUpdateKind.LeftButtonPressed && !selectsMore && TargetOfTheLinkAt(e.GetPosition(_view), e.KeyModifiers) is {} target ? new PressOnALink(e.GetPosition(_view), target) : null;
      if(pressed == PointerUpdateKind.RightButtonPressed) PutTheCaretWhereAMenuIsFor(e);
   }

   ///<summary>A menu is for what is selected where the pointer is, or else for that place.</summary>
   void PutTheCaretWhereAMenuIsFor(PointerPressedEventArgs e)
   {
      _view.TextArea.Focus(NavigationMethod.Pointer);
      if(_view.GetPositionFromPoint(e.GetPosition(_view)) is not {} position) return;

      var offset = _view.Document.GetOffset(position.Location);
      if(!_view.TextSelection.Includes(offset)) _view.TextSelection = TextSelection.CaretAt(offset);
   }

   void Release(object? sender, PointerReleasedEventArgs e)
   {
      var clicked = TargetClickedBy(e);

      _pressedOnALink = null;
      if(clicked is not null) _editor.RaiseEvent(new LinkClickedEventArgs(clicked, e.KeyModifiers));
   }

   string? TargetClickedBy(PointerReleasedEventArgs e) => _pressedOnALink is {} press && press.IsClickedBy(e.GetPosition(_view), TargetOfTheLinkAt(e.GetPosition(_view), e.KeyModifiers)) ? press.Target : null;

   ///<summary>Where what a click with <paramref name="modifiers"/> at <paramref name="pointInTheView"/> follows leads. Null when nothing is there.</summary>
   ///<remarks>A link is one that the markdown has, or else one of the application's, or else a URL. With the keys that links are followed with, it's first of all a line that includes code. None is beside the text, also not beside a row that the line wraps after.</remarks>
   internal string? TargetOfTheLinkAt(Point pointInTheView, KeyModifiers modifiers)
   {
      var textView = _view.TextArea.TextView;
      var point = _view.TranslatePoint(pointInTheView, textView)!.Value + textView.ScrollOffset;
      if(textView.GetVisualLineFromVisualTop(point.Y) is not {} line) return null;

      var pointedAt = line.GetTextViewPositionFloor(point, allowVirtualSpace: false);
      if(IsBesideTheText(pointedAt)) return null;

      var column = pointedAt.VisualColumn;
      var offset = line.FirstDocumentLine.Offset + line.GetRelativeOffset(column);
      return (_view.FollowsLinksWith(modifiers) ? _editor.TargetOfTheCodeIncludedAt(offset) : null) ?? _editor.TargetOfTheLinkAt(offset) ?? UrlAt(column, line);

      bool IsBesideTheText(TextViewPosition position) => position.IsAtEndOfLine || position.VisualColumn >= line.VisualLength;
   }

   static string? UrlAt(int column, VisualLine line) =>
      line.Elements.OfType<VisualLineLinkText>().FirstOrDefault(it => it.VisualColumn <= column && column < it.VisualColumn + it.VisualLength)?.NavigateUri.OriginalString;
}
