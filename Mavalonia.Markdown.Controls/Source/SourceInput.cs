using Avalonia;
using Avalonia.Input;
using AvaloniaEdit;
using Mavalonia.Markdown.Controls.Clipboards;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>What a person does in the source view of a <see cref="MarkdownEditor"/>, other than what any <see cref="TextEditor"/> does.</summary>
class SourceInput
{
   readonly PointerInput _pointer;

   internal SourceInput(MarkdownEditor editor, TextEditor view)
   {
      ClipboardInput = new ClipboardInput(editor, view);
      _pointer = new PointerInput(editor, view);
      _ = new KeyboardInput(editor, view, ClipboardInput);
      LeaveFindingToTheApplication(view);
   }

   internal IClipboardInput ClipboardInput { get; }

   ///<summary>Where a click at <paramref name="point"/> of the view leads, without any keys. Null when no link is there.</summary>
   internal string? TargetOfTheLinkAt(Point point) => _pointer.TargetOfTheLinkAt(point, KeyModifiers.None);

   ///<summary>
   /// AvaloniaEdit puts a search box of its own in each <see cref="TextEditor"/> as its template is applied, which takes Ctrl+F, F3 and Shift+F3, also while it's closed.<br/>
   /// Finding is the application's, as it is in the rendered view: the keys go on to it, and it highlights what it finds in <see cref="MarkdownEditor.Highlights"/>.
   ///</summary>
   static void LeaveFindingToTheApplication(TextEditor view) => view.TemplateApplied += (_, _) => view.SearchPanel.Uninstall();
}
