using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.VisualStudio.Documents;
using Mavalonia.EditorPlugins.VisualStudio.Links;
using Mavalonia.EditorPlugins.VisualStudio.Shortcuts;
using Mavalonia.EditorPlugins.VisualStudio.Spelling;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Editor;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.TextManager.Interop;
using Std97 = Microsoft.VisualStudio.VSConstants.VSStd97CmdID;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>The tab in which a Markdown file is edited with Mavalonia.</summary>
sealed class MarkdownTab : WindowPane, IOleCommandTarget
{
   readonly IVsTextLines _textLines;
   readonly Editors _editors;
   readonly Border _around = new();

   ///<summary>Null until Visual Studio has read the file.</summary>
   [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "It's disposed when Visual Studio closes the tab, which it does before it disposes of it.")]
   Editing? _editing;

   ///<param name="textLines">The document, which is open in other tabs too, or which Visual Studio hasn't read yet.</param>
   ///<param name="editors">The editors of all tabs.</param>
   internal MarkdownTab(IVsTextLines textLines, Editors editors) : base(null)
   {
      _textLines = textLines;
      _editors = editors;
      Content = _around;
      ShowTheBackground();
   }

   protected override void Initialize()
   {
      base.Initialize();
      if(TextBuffer is not null) StartEditing();
      else _ = new ReadingOfAFile(_textLines, StartEditing);
   }

   void StartEditing()
   {
      _editing = new Editing(this, TextBuffer!);
      _around.Child = _editing.Host;
      _editing.Open();
   }

   ///<summary>Null until Visual Studio has read the file into it.</summary>
   ITextBuffer? TextBuffer => ComponentOf<IVsEditorAdaptersFactoryService>().GetDocumentBuffer(_textLines);

   T ComponentOf<T>() where T : class => ((IComponentModel)GetService(typeof(SComponentModel))).GetService<T>();

   protected override void OnClose()
   {
      _around.Child = null;
      _editing?.Dispose();
      base.OnClose();
   }

   ///<summary>What is seen before the editor is. To be called again when it has changed.</summary>
   internal void ShowTheBackground()
   {
      _around.Background = new SolidColorBrush(_editors.Background);
      if(_editing is not null) _editing.Host.Background = _editors.Background;
   }

   ///<summary>Goes on in another editor process, after the one that showed the editor has ended.</summary>
   internal void OpenAgain()
   {
      _around.Child = _editing!.Host;
      _editing.Open();
      _editing.Host.ShowTheEditor();
      TakeTheFocusIfActive();
   }

   void TakeTheFocusIfActive()
   {
      if(Frame.IsActive) _editing!.Host.GiveTheEditorTheFocus();
   }

   ///<summary>In place of the editor, which has no process that shows it.</summary>
   internal void ShowThatTheProcessEnded() => _around.Child = new ProcessEndedNotice(_editors.StartAProcessIfThereIsNone);

   internal void TakeIn(MessageToIde message, KeyBindings keyBindings)
   {
      switch(message)
      {
         case MessageToIde.Edit edit: _editing!.Make(edit); break;
         case MessageToIde.Focused:
            Activate();
            keyBindings.StopAwaitingASecondStroke();
            break;
         case MessageToIde.Key key: keyBindings.Take(key); break;
         case MessageToIde.MouseButton button: KeyBindings.Click(button); break;
         case MessageToIde.OpenFile file: new LinkedFile(file, PathOfTheDocument).Show(this); break;
         case MessageToIde.OpenWebPage page: VsShellUtilities.OpenBrowser(page.Address); break;
         case MessageToIde.FindMisspelled question: _editing!.Words.RespondAsync(question).FileAndForget("mavalonia/spelling/find"); break;
         case MessageToIde.GetSuggestions question: _editing!.Words.RespondAsync(question).FileAndForget("mavalonia/spelling/suggest"); break;
         case MessageToIde.AddToDictionary added: AddToDictionary(added.Word); break;
         default: throw new ArgumentOutOfRangeException(nameof(message), message, "Nothing takes it in.");
      }
   }

   ///<summary>The file that has the words may be one that can't be written, such as one that is read-only, or one that isn't of ReSharper's settings in spite of its name.</summary>
   void AddToDictionary(string word)
   {
      try
      {
         _editing!.Words.AddToDictionary(word);
      }
      catch(Exception refused) when(refused is IOException or UnauthorizedAccessException or InvalidDataException)
      {
         VsShellUtilities.ShowMessageBox(this, refused.Message, $"\"{word}\" can't be added to the dictionary", OLEMSGICON.OLEMSGICON_WARNING, OLEMSGBUTTON.OLEMSGBUTTON_OK, OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
      }
   }

   ///<summary>Does nothing while Visual Studio hasn't read the file yet.</summary>
   internal void NotifyDictionariesChanged() => _editing?.Words.NotifyDictionariesChanged();

   ///<summary>Has Visual Studio take the tab for the one that the user works in, which it doesn't notice by itself when the user clicks in the editor.</summary>
   void Activate()
   {
      if(!Frame.IsActive) Frame.Show();
   }

   FrameOfATab Frame => new((IVsWindowFrame)GetService(typeof(SVsWindowFrame)));

   string PathOfTheDocument => PathOfTheFile ?? throw new InvalidOperationException("The text buffer isn't that of a file.");

   ///<summary>Null when the text buffer isn't that of a file.</summary>
   string? PathOfTheFile => ComponentOf<ITextDocumentFactoryService>().TryGetTextDocument(TextBuffer!, out var document) ? document.FilePath : null;

   string? FolderOfTheDocument => Path.GetDirectoryName(PathOfTheFile) is { Length: > 0 } folder ? folder : null;

   int IOleCommandTarget.QueryStatus(ref Guid group, uint count, OLECMD[] commands, IntPtr text)
   {
      if(UndoesOrRedoes(group, commands[0].cmdID)) return UndoManager.QueryStatus(ref group, count, commands, text);
      if(!IsViewCode(group, commands[0].cmdID)) return CommandsOfTheBase.QueryStatus(ref group, count, commands, text);

      commands[0].cmdf = (uint)(OLECMDF.OLECMDF_SUPPORTED | OLECMDF.OLECMDF_ENABLED);
      return VSConstants.S_OK;
   }

   int IOleCommandTarget.Exec(ref Guid group, uint command, uint how, IntPtr input, IntPtr output)
   {
      if(UndoesOrRedoes(group, command)) return UndoManager.Exec(ref group, command, how, input, output);
      if(!IsViewCode(group, command)) return CommandsOfTheBase.Exec(ref group, command, how, input, output);

      var result = VsShellUtilities.TryOpenDocument(this, PathOfTheDocument, VSConstants.LOGVIEWID.Code_guid, out _, out _, out var textEditor);
      return ErrorHandler.Failed(result) ? result : textEditor.Show();
   }

   IOleCommandTarget CommandsOfTheBase => (IOleCommandTarget)GetService(typeof(System.ComponentModel.Design.IMenuCommandService));

   ///<summary>That of the document, which is the same for all its tabs. It carries out the commands itself, those for several steps at once too.</summary>
   IOleCommandTarget UndoManager
   {
      get
      {
         ErrorHandler.ThrowOnFailure(_textLines.GetUndoManager(out var undoManager));
         return (IOleCommandTarget)undoManager;
      }
   }

   static bool UndoesOrRedoes(Guid group, uint command) => group == VSConstants.GUID_VSStandardCommandSet97
                                                        && (Std97)command is Std97.Undo or Std97.Redo or Std97.MultiLevelUndo or Std97.MultiLevelRedo or Std97.MultiLevelUndoList or Std97.MultiLevelRedoList;

   static bool IsViewCode(Guid group, uint command) => group == VSConstants.GUID_VSStandardCommandSet97 && (Std97)command == Std97.ViewCode;

   ///<summary>The document and the editor of it, once Visual Studio has read the file.</summary>
   sealed class Editing : IDisposable
   {
      readonly MarkdownTab _tab;
      readonly int _number;
      readonly TextBufferDocument _document;
      readonly SynchronizedDocument _synchronizedDocument;
      readonly UnclaimedFocus _unclaimedFocus;

      internal Editing(MarkdownTab tab, ITextBuffer textBuffer)
      {
         _tab = tab;
         _number = tab._editors.Add(tab);
         _document = new TextBufferDocument(textBuffer,
                                            tab.FolderOfTheDocument,
                                            tab.ComponentOf<ITextBufferUndoManagerProvider>().GetTextBufferUndoManager(textBuffer).TextBufferUndoHistory,
                                            tab.ComponentOf<IEditorOptionsFactoryService>().GetOptions(textBuffer));
         _synchronizedDocument = new SynchronizedDocument(_document, _number, tab._editors.Send);
         Host = new EditorHost(_number, tab._editors.Send) { Background = tab._editors.Background };
         _unclaimedFocus = new UnclaimedFocus(Host, tab.TakeTheFocusIfActive);
         Words = new SpellingResponder(tab._editors.SpellChecker, _number, tab._editors.Send);
      }

      internal SpellingResponder Words { get; }

      internal EditorHost Host { get; }

      internal void Open()
      {
         Words.DropPendingQuestions();
         _synchronizedDocument.Open();
      }

      internal void Make(MessageToIde.Edit edit) => _synchronizedDocument.Make(edit);

      public void Dispose()
      {
         Words.DropPendingQuestions();
         _unclaimedFocus.Dispose();
         _synchronizedDocument.Dispose();
         _document.Dispose();
         Host.Dispose();
         _tab._editors.Remove(_number);
      }
   }
}
