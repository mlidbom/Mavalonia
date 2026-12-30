using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaEdit.Document;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Images;
using Mavalonia.EditorPlugins.EditorProcess.Links;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Spelling;
using Mavalonia.EditorPlugins.EditorProcess.Synchronization;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The editor in one tab of the IDE.</summary>
sealed class Editor : IDisposable
{
   readonly int _number;
   readonly Action<MessageToIde> _tellTheIde;
   readonly IWindowsOfTheIde _windowsOfTheIde;
   readonly WindowsInFrontOfIde _windowsInFrontOfIde;
   readonly MarkdownEditor _editor;
   readonly DockPanel _around;
   readonly SynchronizedText _text;
   readonly KeysForTheIde _keysForTheIde;
   readonly IdeSpellChecker _spellChecker;

   ///<summary>Null when the document's file isn't in a folder that others can be beside it in.</summary>
   readonly LocalCodeFiles? _codeFiles;

   ///<inheritdoc cref="_codeFiles"/>
   readonly LocalImages? _images;

   IEmbeddedWindow? _window;

   ///<summary>What had the keyboard focus when the editor lost it.</summary>
   IInputElement? _focusedLast;

   internal Editor(MessageFromIde.Open open, IdeShortcuts shortcuts, Action<MessageToIde> tellTheIde, IWindowsOfTheIde windowsOfTheIde, WindowSizeStore windowSizes)
   {
      _number = open.Editor;
      _tellTheIde = tellTheIde;
      _windowsOfTheIde = windowsOfTheIde;
      _windowsInFrontOfIde = new WindowsInFrontOfIde(() => _window!, windowSizes);

      var document = new TextDocument(open.Text);
      document.UndoStack.SizeLimit = 0; // The IDE undoes.
      _text = new SynchronizedText(document, open.LineBreak, Send);

      _codeFiles = open.Folder is {} folder ? new LocalCodeFiles(folder) : null;
      _images = open.Folder is {} folderOfTheImages ? new LocalImages(folderOfTheImages) : null;
      _spellChecker = new IdeSpellChecker(_number, tellTheIde);
      _editor = new MarkdownEditor
      {
         Document = document,
         ReadsFrontMatter = true,
         CodeFiles = _codeFiles,
         LoadImage = _images is null ? null : _images.Load,
         Padding = new Thickness(24, 16),
         Selection = TextSelection.CaretAt(0),
         SpellChecker = _spellChecker,
         ShowDiagramWindow = _windowsInFrontOfIde.ShowDiagramWindow,
         ShowCodeWindow = _windowsInFrontOfIde.ShowCodeWindow
      };
      _around = new DockPanel { Children = { new FindBar { Editor = _editor, [DockPanel.DockProperty] = Dock.Top }, _editor } };
      EditorAppearance.Follow(_editor, _around);
      _ = new ViewSwitch(_editor, _around); // Before the keys for the IDE: this one is the editor's.
      _around.AddHandler(MarkdownView.LinkClickedEvent, OpenTheLink);
      _around.AddHandler(InputElement.PointerPressedEvent, GiveTheIdeAButtonOfItsOwn, RoutingStrategies.Tunnel);
      _keysForTheIde = new KeysForTheIde(_around, shortcuts, UndoesOrRedoesInTheText, key => _tellTheIde(key.InEditor(_number)));
   }

   ///<inheritdoc cref="MarkdownEditor.MaxLineLength"/>
   internal int? MaxLineLength { get => _editor.MaxLineLength; set => _editor.MaxLineLength = value; }

   ///<inheritdoc cref="MarkdownEditor.MaxDiffLines"/>
   internal int? MaxDiffLines { get => _editor.MaxDiffLines; set => _editor.MaxDiffLines = value; }

   ///<summary>A click without Ctrl only puts the caret in the link, to edit it.</summary>
   void OpenTheLink(object? sender, LinkClickedEventArgs click)
   {
      if(click.KeyModifiers == KeyModifiers.Control && new LinkTarget(click.Target).OpeningIn(_number) is {} opening) _tellTheIde(opening);
   }

   void GiveTheIdeAButtonOfItsOwn(object? sender, PointerPressedEventArgs press)
   {
      int? button = press.Properties.PointerUpdateKind switch
      {
         PointerUpdateKind.XButton1Pressed => 4,
         PointerUpdateKind.XButton2Pressed => 5,
         _ => null
      };
      if(button is not {} forTheIde) return;

      press.Handled = true;
      _tellTheIde(new MessageToIde.MouseButton(_number, forTheIde));
   }

   ///<summary>The IDE's document has the undo of the text, which its text editor and this one share. The box of the find bar has an undo of its own.</summary>
   bool UndoesOrRedoesInTheText(KeyEventArgs e)
   {
      var keys = Application.Current!.PlatformSettings!.HotkeyConfiguration;
      return _editor.IsKeyboardFocusWithin && keys.Undo.Concat(keys.Redo).Any(it => it.Matches(e));
   }

   public void Dispose()
   {
      Hide(); // Before the windows are closed, each of which gives the keyboard focus back to an editor that is shown.
      _windowsInFrontOfIde.CloseCodeWindows();
      _codeFiles?.Dispose();
      _images?.Dispose();
      _text.Dispose();
      _editor.Document = new TextDocument(); // So that a window that a diagram of it is still edited in says that the diagram is gone, rather than puts the source where nobody gets it.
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
         case MessageFromIde.Words answer: _spellChecker.TakeIn(answer); break;
         case MessageFromIde.DictionariesChanged: _spellChecker.TellThatTheDictionariesHaveChanged(); break;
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
         if(_focusedLast is not { IsEffectivelyVisible: true } focusedLast || !focusedLast.Focus()) _editor.FocusTheView();
         _tellTheIde(new MessageToIde.Focused(_number));
      }
      else
      {
         _focusedLast = TopLevel.GetTopLevel(_around)?.FocusManager?.GetFocusedElement();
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
