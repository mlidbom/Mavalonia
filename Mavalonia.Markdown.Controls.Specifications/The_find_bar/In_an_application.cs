using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

///<summary>What an application does with a <see cref="FindBar"/>.</summary>
public class In_an_application
{
   readonly EditorWithAFindBar _editor = new("‸one two\n\none two");

   [XFOnUIThread] public void it_takes_no_room_while_it_is_closed() => _editor.Editor.Bounds.Must().Be(new Rect(_editor.AllOfTheWindow.Bounds.Size));

   [XFOnUIThread] public void it_takes_the_keys_that_the_application_chooses_and_not_the_ones_it_has_otherwise()
   {
      _editor.FindBar.OpenGesture = new KeyGesture(Key.G, KeyModifiers.Control);
      _editor.FindBar.NextMatchGesture = new KeyGesture(Key.F4);
      _editor.FindBar.PreviousMatchGesture = null;

      new[]
      {
         _editor.PressCtrlF().Says,
         _editor.Press(PhysicalKey.G, RawInputModifiers.Control).Type("two").Says,
         _editor.Press(PhysicalKey.F4).Says,
         _editor.Press(PhysicalKey.F3).Says,
         _editor.Press(PhysicalKey.F3, RawInputModifiers.Shift).Says
      }.Must().SequenceEqual([null, "1 of 2", "2 of 2", "2 of 2", "2 of 2"]);
   }

   [XFOnUIThread] public void it_leaves_the_keys_that_it_has_no_use_for_to_the_application()
   {
      var received = new List<KeyGesture>();
      _editor.AllOfTheWindow.KeyDown += (_, press) => received.Add(new KeyGesture(press.Key, press.KeyModifiers));

      _editor.Press(PhysicalKey.Escape).PressCtrlF().Press(PhysicalKey.Enter, RawInputModifiers.Control).Press(PhysicalKey.F3).Press(PhysicalKey.Escape).Press(PhysicalKey.Escape);
      received.Must().SequenceEqual([new(Key.Escape), new(Key.Enter, KeyModifiers.Control), new(Key.Escape)]);
   }

   [XFOnUIThread] public void it_goes_from_match_to_match_as_the_application_says()
   {
      _editor.Find("two");
      _editor.FindBar.SelectNextMatch();
      var next = _editor.Says;
      _editor.FindBar.SelectPreviousMatch();
      (next, _editor.Says).Must().Be(("2 of 2", "1 of 2"));
   }

   [XFOnUIThread] public void it_closes_as_the_application_says_and_leaves_the_focus_where_it_is_when_the_bar_does_not_have_it()
   {
      var button = new Button { Content = "Close the bar", [DockPanel.DockProperty] = Dock.Bottom };
      _editor.AllOfTheWindow.Children.Insert(0, button);
      _editor.Find("two");
      button.Focus();
      _editor.FindBar.Close();
      (_editor.State, button.IsFocused).Must().Be((FindBarAsSeen.Closed(PartWithTheFocus.Other), true));
   }

   public class that_gives_an_open_one_another_editor : In_an_application
   {
      readonly MarkdownEditor _another = new() { Document = new TextDocument("two") };

      public that_gives_an_open_one_another_editor()
      {
         _editor.AllOfTheWindow.Children.Insert(0, _another);
         _editor.Find("two");
         _editor.FindBar.Editor = _another;
         HeadlessWindow.DoWhatIsPending();
      }

      [XFOnUIThread] public void it_finds_in_that() => _editor.Says.Must().Be("1 match");
      [XFOnUIThread] public void it_highlights_nothing_in_the_one_before() => _editor.Highlighted("one two").Must().BeEmpty();

      [XFOnUIThread] public void it_takes_no_keys_of_the_one_before()
      {
         _editor.FindBar.Close();
         _editor.Editor.FocusTheView();
         _editor.PressCtrlF().Says.Must().BeNull();
      }

      [XFOnUIThread] public void it_takes_the_keys_of_that()
      {
         _editor.FindBar.Close();
         _another.FocusTheView();
         _editor.PressCtrlF().Says.Must().Be("1 match");
      }
   }

   [XFOnUIThread] public void it_leaves_the_keys_of_its_editor_to_the_application_while_the_bar_is_out_of_the_window()
   {
      var received = new List<KeyGesture>();
      _editor.AllOfTheWindow.KeyDown += (_, press) => received.Add(new KeyGesture(press.Key, press.KeyModifiers));

      _editor.Find("two").AllOfTheWindow.Children.Remove(_editor.FindBar);
      _editor.Editor.FocusTheView();
      _editor.PressCtrlF().Press(PhysicalKey.F3).Press(PhysicalKey.Escape);
      received.Must().SequenceEqual([new(Key.F, KeyModifiers.Control), new(Key.F3), new(Key.Escape)]);
   }

   public class that_takes_an_open_one_and_its_editor_out_of_the_window_and_puts_them_back : In_an_application
   {
      public that_takes_an_open_one_and_its_editor_out_of_the_window_and_puts_them_back()
      {
         _editor.Find("two");
         _editor.Window.Content = new Panel();
         _editor.Editor.Document.Insert(0, "two ");
         _editor.Window.Content = _editor.AllOfTheWindow;
      }

      [XFOnUIThread] public void it_is_open_and_finds_in_the_text_that_is_there_now() => _editor.State.Must().Be(new FindBarAsSeen("two", "2 of 3", PartWithTheFocus.Other));
      [XFOnUIThread] public void it_highlights_what_it_finds() => _editor.Highlighted("two one", "one two").Must().SequenceEqual(["two one"]);
   }
}
