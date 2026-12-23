using Avalonia.Controls;
using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>A <see cref="MarkdownEditor"/> that a person is writing in, with a box for a title before it and a button that sends after it. What it edits is said as in an <see cref="EditorInAWindow"/>.</summary>
class EditorInAForm
{
   readonly TextBox _title = new();
   readonly Button _send = new() { Content = "Send" };
   readonly StackPanel _form;
   readonly EditorInAWindow _editor;

   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="showsSource">The editor's <see cref="MarkdownEditor.ShowsSource"/>.</param>
   internal EditorInAForm(string markdown, bool showsSource = false)
   {
      _editor = new EditorInAWindow(markdown);
      _editor.Window.Content = new Panel(); // The editor can't be put in the form before it's out of the window.
      _form = new StackPanel { Children = { _title, _editor.Editor, _send } };
      _editor.Window.Content = _form;
      _editor.Editor.ShowsSource = showsSource;
      _editor.Editor.FocusTheView();
      _send.Click += (_, _) => TimesSent++;
   }

   internal string Markdown => _editor.Markdown;
   internal int TimesSent { get; private set; }

   ///<summary>What a person has written, and where they are.</summary>
   internal (string Markdown, PartOfAForm Focused) State => (Markdown, Focused);

   ///<summary>What gets the keys that are pressed next.</summary>
   PartOfAForm Focused => _title.IsKeyboardFocusWithin ? PartOfAForm.Title
                          : _editor.Editor.IsKeyboardFocusWithin ? PartOfAForm.Editor
                          : _send.IsKeyboardFocusWithin ? PartOfAForm.Send
                          : throw new InvalidOperationException("Nothing in the form has the focus.");

   internal EditorInAForm Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _editor.Press(key, modifiers);
      return this;
   }

   ///<summary>Uses <paramref name="key"/> for something of the application's own, whatever is pressed with it, as a handler on what the editor is in does.</summary>
   ///<returns>The modifiers of each press of it that reached the application.</returns>
   internal IReadOnlyList<KeyModifiers> UseInTheApplication(Key key)
   {
      var used = new List<KeyModifiers>();
      _form.KeyDown += (_, press) =>
      {
         if(press.Key != key) return;
         used.Add(press.KeyModifiers);
         press.Handled = true;
      };
      return used;
   }
}
