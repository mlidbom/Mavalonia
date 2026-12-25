using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using AvaloniaEdit.Document;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Synchronization;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The editor in one tab of the IDE.</summary>
sealed class Editor : IDisposable
{
   readonly int _number;
   readonly Action<MessageToIde> _tellTheIde;
   readonly IWindowsOfTheIde _windowsOfTheIde;
   readonly MarkdownEditor _editor;
   readonly Border _around;
   readonly SynchronizedText _text;
   readonly KeysForTheIde _keysForTheIde;
   IEmbeddedWindow? _window;

   internal Editor(int number, string text, IdeShortcuts shortcuts, Action<MessageToIde> tellTheIde, IWindowsOfTheIde windowsOfTheIde)
   {
      _number = number;
      _tellTheIde = tellTheIde;
      _windowsOfTheIde = windowsOfTheIde;

      var document = new TextDocument(text);
      document.UndoStack.SizeLimit = 0; // The IDE's document has the undo of the text, which its text editor and this one share.
      _text = new SynchronizedText(document, Send);

      _editor = new MarkdownEditor { Document = document, ReadsFrontMatter = true, Padding = new Thickness(24, 16), Selection = TextSelection.CaretAt(0) };
      _around = new Border { Child = _editor, Background = Brushes.White };
      _keysForTheIde = new KeysForTheIde(_around, shortcuts, key => _tellTheIde(key.InEditor(_number)));
   }

   public void Dispose()
   {
      Hide();
      _text.Dispose();
   }

   void Send(UnconfirmedEdit edit, int changesBefore) => _tellTheIde(new MessageToIde.Edit(_number, changesBefore, edit.Replacements, edit.UndoStep));

   internal void Handle(MessageFromIde.ToAnEditor message)
   {
      switch(message)
      {
         case MessageFromIde.Show show: Show((nint)show.Window); break;
         case MessageFromIde.Hide: Hide(); break;
         case MessageFromIde.Fit: _window?.Fit(); break;
         case MessageFromIde.Focus: _window?.Focus(); break;
         case MessageFromIde.Change change: TakeIn(change); break;
         case MessageFromIde.Confirm confirm: _text.Confirm(confirm.Edits); break;
         case MessageFromIde.Reset reset: _text.Reset(reset.Text); break;
         default: throw new ArgumentOutOfRangeException(nameof(message), message, "It isn't for an editor that is open.");
      }
   }

   void Show(nint window)
   {
      Hide();
      _window = _windowsOfTheIde.Embed(_around, window, FocusChanged);
   }

   void Hide()
   {
      _window?.Dispose();
      _window = null;
   }

   void FocusChanged(bool hasTheFocus)
   {
      if(hasTheFocus)
      {
         _editor.FocusTheView();
         _tellTheIde(new MessageToIde.Focused(_number));
      }
      else
      {
         _keysForTheIde.LoseTheFocus();
      }
   }

   void TakeIn(MessageFromIde.Change change)
   {
      var end = _text.TakeIn(change.EditsBefore, change.Replacements);
      if(!change.IsUndo) return;

      _editor.Selection = TextSelection.CaretAt(end);
      _editor.BringTheSelectionIntoView();
   }
}
