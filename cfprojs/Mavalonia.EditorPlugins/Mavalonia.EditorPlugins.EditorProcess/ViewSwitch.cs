using Avalonia.Controls;
using Avalonia.Input;
using Mavalonia.Markdown.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>Lets the user switch an editor between its text as it's rendered and its Markdown source, by a key and in its menu.</summary>
sealed class ViewSwitch
{
   static readonly KeyGesture Gesture = new(Key.M, KeyModifiers.Control | KeyModifiers.Shift);

   readonly MarkdownEditor _editor;

   ///<param name="editor">The editor.</param>
   ///<param name="around">What the editor is in, together with its find bar: the key works in both.</param>
   internal ViewSwitch(MarkdownEditor editor, Control around)
   {
      _editor = editor;
      around.KeyDown += SwitchByTheKey;
      editor.MenuOpening += AddToTheMenu;
   }

   void SwitchByTheKey(object? sender, KeyEventArgs e)
   {
      if(!Gesture.Matches(e)) return;

      e.Handled = true;
      Switch();
   }

   void AddToTheMenu(object? sender, MenuOpeningEventArgs menu)
   {
      var source = new MenuItem { Header = "Show Markdown source", InputGesture = Gesture, ToggleType = MenuItemToggleType.CheckBox, IsChecked = _editor.ShowsSource };
      source.Click += (_, _) => Switch();
      menu.Items.Add(new Separator());
      menu.Items.Add(source);
   }

   ///<summary>The caret stays where it is in the text, and what is typed next goes there, also when the focus was in the find bar.</summary>
   void Switch()
   {
      _editor.ShowsSource = !_editor.ShowsSource;
      _editor.FocusTheView();
   }
}
