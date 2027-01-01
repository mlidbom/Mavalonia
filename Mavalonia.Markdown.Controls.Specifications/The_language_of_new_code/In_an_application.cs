using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>What the application that the editor is in notices of the box: that the document changes, and nothing else.</summary>
public class In_an_application
{
   readonly EditorThatAsksForALanguage _editor = new();
   readonly TextBox _other = new() { [DockPanel.DockProperty] = Dock.Bottom };
   readonly Border _withoutTheKeyboard = new() { Height = 30, Background = Brushes.Gray, [DockPanel.DockProperty] = Dock.Top };
   readonly DockPanel _application = new();
   readonly List<string> _seen = [];

   public In_an_application()
   {
      _editor.Window.Content = new Panel(); // The editor can't be put in the application's panel before it's out of the window.
      _application.Children.Add(_other);
      _application.Children.Add(_withoutTheKeyboard);
      _application.Children.Add(_editor.Editor);
      _editor.Window.Content = _application;
      _editor.Editor.FocusTheView();
      _editor.Type("```");
   }

   ///<summary>As an application does that has uses of its own for keys, such as to send what is written.</summary>
   void WatchWith<TEvent>(RoutedEvent<TEvent> routedEvent, Func<TEvent, string> describe) where TEvent : RoutedEventArgs
   {
      foreach(var control in new Control[] { _application, _editor.Editor })
         foreach(var route in new[] { RoutingStrategies.Tunnel, RoutingStrategies.Bubble })
            control.AddHandler(routedEvent, (_, e) => _seen.Add(describe(e)), route, handledEventsToo: true);
   }

   public class that_watches_the_keys : In_an_application
   {
      public that_watches_the_keys()
      {
         WatchWith(InputElement.KeyDownEvent, it => $"{it.KeyModifiers} {it.Key}");
         WatchWith(InputElement.TextInputEvent, it => $"typed {it.Text}");
      }

      [XFOnUIThread] public void it_sees_none_that_is_pressed_in_the_box()
      {
         _editor.Type("c").Press(PhysicalKey.ArrowDown).Press(PhysicalKey.ArrowUp).Press(PhysicalKey.ArrowLeft).Press(PhysicalKey.Tab).Press(PhysicalKey.Tab, RawInputModifiers.Shift).Press(PhysicalKey.Tab, RawInputModifiers.Control)
                .Press(PhysicalKey.Enter, RawInputModifiers.Control).Press(PhysicalKey.Enter, RawInputModifiers.Shift).Press(PhysicalKey.L, RawInputModifiers.Control).Press(PhysicalKey.M, RawInputModifiers.Control | RawInputModifiers.Shift).Press(PhysicalKey.F5);
         _editor.Seen.Must().Be(new LanguageBoxAsSeen("c", Selected: "C"));
         _seen.Must().BeEmpty();
      }

      [XFOnUIThread] public void it_does_not_see_the_Enter_that_takes_the_language() => _editor.Type("c").PressEnter().Must().Satisfy(it => !it.IsAsking && it.Markdown == "```c\n‸\n```" && _seen.Count == 0);
      [XFOnUIThread] public void it_does_not_see_the_Enter_that_takes_none() => _editor.PressEnter().Must().Satisfy(it => !it.IsAsking && _seen.Count == 0);
      [XFOnUIThread] public void it_does_not_see_the_Escape_that_leaves_the_box() => _editor.PressEscape().Must().Satisfy(it => !it.IsAsking && _seen.Count == 0);

      [XFOnUIThread] public async Task it_does_not_see_the_keys_that_paste_a_word_in_the_box()
      {
         await _editor.Paste("cs");
         _editor.Seen.Must().Be(new LanguageBoxAsSeen("cs", Selected: "C# csharp"));
         _seen.Must().BeEmpty();
      }

      [XFOnUIThread] public void it_sees_those_that_are_pressed_once_the_box_is_closed()
      {
         _editor.PressEnter().Type("x");
         _seen.Must().SequenceEqual(["typed x", "typed x", "typed x", "typed x"]);
      }
   }

   public class that_watches_the_focus : In_an_application
   {
      public that_watches_the_focus()
      {
         _editor.PressEscape().Undo(); // So that it watches from before the box opens.
         _application.GotFocus += (_, e) => _seen.Add($"{NameOf(e.NewFocusedElement)} got it");
         _application.LostFocus += (_, e) => _seen.Add($"{NameOf(e.OldFocusedElement)} lost it to {NameOf(e.NewFocusedElement)}");
         _editor.Editor.LostFocus += (_, _) => _seen.Add("the editor was told");
         _editor.Type("```");
      }

      string NameOf(object? element) => ReferenceEquals(element, _other) ? "the other" : element is Visual visual && _editor.Editor.IsVisualAncestorOf(visual) ? "the editor" : $"{element ?? "nothing"}";

      [XFOnUIThread] public void it_does_not_see_that_the_box_has_it() => (_editor.TextBox.IsFocused, _seen.Count).Must().Be((true, 0));
      [XFOnUIThread] public void it_does_not_see_that_it_comes_back_with_a_language() => _editor.Type("cs").PressEnter().Must().Satisfy(it => it.Editor.IsKeyboardFocusWithin && _seen.Count == 0);
      [XFOnUIThread] public void it_does_not_see_that_it_comes_back_without_a_language() => _editor.PressEscape().Must().Satisfy(it => it.Editor.IsKeyboardFocusWithin && _seen.Count == 0);

      [XFOnUIThread] public void it_does_not_see_that_it_comes_back_by_a_click_in_the_editor()
      {
         _editor.Window.Click(_editor.Window.PointOf(_editor.Editor, new Point(300, 18)));
         (_editor.IsAsking, _editor.Editor.IsKeyboardFocusWithin, _seen.Count).Must().Be((false, true, 0));
      }

      [XFOnUIThread] public void it_sees_that_the_editor_loses_it_when_something_else_is_clicked()
      {
         _editor.Window.ClickTheCenterOf(_other);
         (_editor.IsAsking, _other.IsFocused).Must().Be((false, true));
         _seen.Must().SequenceEqual(["the editor was told", "the editor lost it to the other", "the other got it"]);
      }

      [XFOnUIThread] public void it_sees_that_the_editor_loses_it_when_it_gives_it_to_something_else()
      {
         _other.Focus();
         (_editor.IsAsking, _other.IsFocused).Must().Be((false, true));
         _seen.Must().SequenceEqual(["the editor was told", "the editor lost it to the other", "the other got it"]);
      }

      [XFOnUIThread] public void it_sees_that_the_editor_loses_it_afterwards_as_ever()
      {
         _editor.PressEscape();
         _other.Focus();
         _seen.Must().SequenceEqual(["the editor was told", "the editor lost it to the other", "the other got it"]);
      }
   }

   [XFOnUIThread] public void that_gives_the_keyboard_to_the_editor_closes_the_box()
   {
      _editor.Editor.FocusTheView();
      (_editor.IsAsking, _editor.Type("x").Markdown).Must().Be((false, "```\nx‸\n```"));
   }

   [XFOnUIThread] public void where_something_is_clicked_that_does_not_take_the_keyboard_the_box_closes_and_the_code_has_it()
   {
      _editor.Window.ClickTheCenterOf(_withoutTheKeyboard);
      (_editor.IsAsking, _editor.Type("x").Markdown).Must().Be((false, "```\nx‸\n```"));
   }

   [XFOnUIThread] public void that_moves_the_editor_moves_the_box_with_it()
   {
      var before = _editor.Bounds;
      _application.Margin = new Thickness(40, 30, 0, 0);
      HeadlessWindow.DoWhatIsPending();
      _editor.Bounds.Must().Be(before.Translate(new Vector(40, 30)));
   }

   [XFOnUIThread] public void that_takes_the_editor_out_of_the_window_closes_the_box()
   {
      _application.Children.Remove(_editor.Editor);
      HeadlessWindow.DoWhatIsPending();
      _application.Children.Add(_editor.Editor);
      _editor.Editor.FocusTheView();
      (_editor.IsAsking, _editor.Type("x").Markdown).Must().Be((false, "```\nx‸\n```"));
   }

   [XFOnUIThread] public void that_copies_in_the_box_gets_the_text_of_the_box()
   {
      _editor.Type("zig").Press(PhysicalKey.A, RawInputModifiers.Control).Press(PhysicalKey.C, RawInputModifiers.Control);
      _editor.Window.Clipboard.TryGetTextAsync().GetAwaiter().GetResult().Must().Be("zig");
   }
}
