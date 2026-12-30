using Avalonia.Input;
using Avalonia.Input.Platform;
using Mavalonia.Markdown.Controls.Formatting;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Input;

///<summary>What a person does with the keyboard in a <see cref="RenderedEditorView"/>.</summary>
class KeyboardInput
{
   readonly RenderedEditorView _view;
   readonly MovementKeys _movement;
   readonly FormattingKeys _formattingKeys;
   readonly TableGestures _tableGestures;

   internal KeyboardInput(RenderedEditorView view)
   {
      _view = view;
      _movement = new MovementKeys(view);
      _formattingKeys = new FormattingKeys(view);
      _tableGestures = new TableGestures(view);
   }

   PlatformHotkeyConfiguration Hotkeys => _view.Hotkeys;

   internal void Type(TextInputEventArgs e)
   {
      if(_view.Editor is not {} editor || string.IsNullOrEmpty(e.Text) || char.IsControl(e.Text[0])) return;

      e.Handled = true;
      editor.Type(e.Text);
      _view.BringTheCaretIntoView();
   }

   internal void Press(KeyEventArgs e)
   {
      if(_view.Editor is not {} editor || ActionOf(e, editor) is not {} action) return;

      e.Handled = true;
      action();
      _view.BringTheCaretIntoView();
   }

   Action? ActionOf(KeyEventArgs e, RenderedEditor editor) => EditOf(e, editor) ?? _movement.ActionOf(e, editor) ?? SelectionOf(e, editor) ?? ClipboardActionOf(e);

   Action? EditOf(KeyEventArgs e, RenderedEditor editor)
   {
      if(_view.StartNewBlockGesture?.Matches(e) == true) return editor.StartNewBlock;
      if(_view.BreakLineGesture?.Matches(e) == true) return editor.BreakLine;
      if(Is(Hotkeys.Undo, e)) return editor.Undo;
      if(Is(Hotkeys.Redo, e)) return editor.Redo;
      if(_formattingKeys.FormatToggledBy(e) is {} format) return () => editor.Toggle(format);
      if(_formattingKeys.ListToggledBy(e) is {} kind) return () => editor.ToggleList(kind);
      if(_formattingKeys.IsATaskListToggledBy(e)) return editor.ToggleTaskList;
      if(_formattingKeys.IsATaskToggledBy(e) && editor.TaskAtTheCaret is {} task) return () => editor.ToggleTask(task);

      if(_tableGestures.FindSide(e) is {} side && editor.Tables.SelectedCells is not null) return () => editor.Tables.InsertBeside(side);

      var isForWords = e.KeyModifiers == Hotkeys.WholeWordTextActionModifiers;
      return (e.Key, e.KeyModifiers) switch
      {
         (Key.Back, KeyModifiers.None or KeyModifiers.Shift) => editor.DeleteCharacterBefore,
         (Key.Back, _) when isForWords => editor.DeleteWordBefore,
         (Key.Delete, KeyModifiers.None) => editor.DeleteCharacterAfter,
         (Key.Delete, _) when isForWords => editor.DeleteWordAfter,
         (Key.Tab, KeyModifiers.None) => Tab(editor),
         (Key.Tab, KeyModifiers.Shift) => ShiftTab(editor),
         _ => null
      };
   }

   ///<summary><see cref="DoNothing"/> where there is nothing to indent. If the key moved the focus there, Enter after it would press whatever is after the editor, such as a button that sends what is written.</summary>
   static Action Tab(RenderedEditor editor) => editor.CaretPosition.Block switch
   {
      TableCell => editor.GoToTheNextCell,
      CodeBlock and not VisualizedCodeBlock => () => editor.Type("   "),
      _ => editor.CanIndent ? editor.Indent : DoNothing
   };

   ///<summary><see cref="DoNothing"/> where there is nothing to outdent, for the same reason as <see cref="Tab"/>.</summary>
   static Action ShiftTab(RenderedEditor editor) => editor.CaretPosition.Block switch
   {
      TableCell => () => editor.Move(CaretMovement.ToTheBlockBefore),
      _ => editor.CanOutdent ? editor.Outdent : DoNothing
   };

   ///<summary>For a key that has nothing to do where the caret is, and isn't to go on to the application either.</summary>
   static void DoNothing() {}

   Action? SelectionOf(KeyEventArgs e, RenderedEditor editor) => Is(Hotkeys.SelectAll, e) ? editor.SelectAll : null;

   Action? ClipboardActionOf(KeyEventArgs e)
   {
      if(_view.CopyAsMarkdownGesture?.Matches(e) == true) return () => _view.ClipboardInput.CopyAsMarkdown().SurfaceExceptions();
      if(Is(Hotkeys.Copy, e)) return () => _view.ClipboardInput.Copy().SurfaceExceptions();
      if(Is(Hotkeys.Cut, e)) return () => _view.ClipboardInput.Cut().SurfaceExceptions();
      if(_view.PasteAsQuoteGesture?.Matches(e) == true) return () => _view.ClipboardInput.PasteAsQuote().SurfaceExceptions();
      if(_view.PasteTextGesture?.Matches(e) == true) return () => _view.ClipboardInput.PasteText().SurfaceExceptions();
      if(Is(Hotkeys.Paste, e)) return () => _view.ClipboardInput.Paste().SurfaceExceptions();
      return null;
   }

   static bool Is(IEnumerable<KeyGesture> gestures, KeyEventArgs e) => gestures.Any(it => it.Matches(e));
}
