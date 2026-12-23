using Avalonia.Input;
using AvaloniaEdit;
using AvaloniaEdit.Editing;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>
/// The text that a person edits in a <see cref="SourceTextEditor"/>. It takes Tab and Shift+Tab, to indent, and leaves Tab to the application with any other modifier key held down, such as Ctrl.<br/>
/// An application may show its next tab with Ctrl+Tab. Where it has no use for the key, Avalonia moves the focus.
///</summary>
///<remarks>Any other <see cref="TextArea"/> types a tab, or indents, whatever other modifier key is held down, unless its <see cref="TextEditorOptions.AcceptsTab"/> is false, and then it doesn't indent either.</remarks>
class SourceTextArea : TextArea
{
   protected override Type StyleKeyOverride => typeof(TextArea);

   protected override void OnKeyDown(KeyEventArgs e)
   {
      if(IsTabForTheApplication(e)) return;

      base.OnKeyDown(e);
   }

   static bool IsTabForTheApplication(KeyEventArgs e) => e is { Key: Key.Tab, KeyModifiers: not (KeyModifiers.None or KeyModifiers.Shift) };
}
