using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Specifications.WindowSizes;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

///<summary>The editors of a <see cref="SimulatedIde"/> with one tab, which is shown and has the keyboard focus. Its window is one in memory.</summary>
public abstract class EditorsOfASimulatedIde : IWindowsOfTheIde, IDisposable
{
   readonly WindowSizesFolder _windowSizesFolder = new();
   readonly EditorProcess.Editors _editors;
   readonly HeadlessWindow _window = new(new Panel());
   Action<bool> _focusChanged = _ => {};
   Control? _shown;

   protected EditorsOfASimulatedIde(string text, string lineBreak = "\n", string? folder = null)
   {
      Ide = new SimulatedIde(text);
      _editors = new EditorProcess.Editors(Ide.Send, this, new WindowSizeStore(_windowSizesFolder.FullName));
      _editors.Handle(new MessageFromIde.Open(SimulatedIde.Editor, text, lineBreak, folder));
      ShowTheEditor();
      Ide.Heard.Clear();
   }

   public void Dispose()
   {
      Dispose(disposing: true);
      GC.SuppressFinalize(this);
   }

   protected virtual void Dispose(bool disposing)
   {
      if(disposing) _windowSizesFolder.Dispose();
   }

   private protected SimulatedIde Ide { get; }

   private protected MarkdownEditor Editor => _shown!.GetVisualDescendants().OfType<MarkdownEditor>().Single();

   ///<summary>The markdown, with ‸ where the caret is.</summary>
   private protected string TextWithTheCaret => Editor.Document.Text.Insert(Editor.Selection.Caret, "‸");

   private protected void PutTheCaretAt(int offset) => Editor.Selection = TextSelection.CaretAt(offset);

   private protected void ShowTheEditor()
   {
      _editors.Handle(new MessageFromIde.Show(SimulatedIde.Editor, 1));
      _editors.Handle(new MessageFromIde.Focus(SimulatedIde.Editor));
      ExchangeMessages();
   }

   ///<summary>As when something else in the IDE gets it, such as a popup.</summary>
   private protected void LoseTheKeyboardFocus()
   {
      _focusChanged(false);
      TopLevel.GetTopLevel(_shown)!.FocusManager!.Focus(null);
   }

   private protected void HideTheEditor() => _editors.Handle(new MessageFromIde.Hide(SimulatedIde.Editor));

   private protected void Tell(MessageFromIde message) => _editors.Handle(message);

   private protected void Type(string text)
   {
      TypeUnnoticedByTheIde(text);
      ExchangeMessages();
   }

   ///<summary>Types <paramref name="text"/>, and leaves what the IDE is told of it on its way.</summary>
   private protected void TypeUnnoticedByTheIde(string text) => _window.Type(text);

   private protected void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _window.Press(key, modifiers);
      ExchangeMessages();
   }

   private protected HeadlessWindow Window => _window;

   ///<summary>Has the IDE and the editors take in what each has told the other, until neither has more to say.</summary>
   private protected void ExchangeMessages()
   {
      HeadlessWindow.DoWhatIsPending();
      while(Ide.HasMessagesToTakeIn || Ide.HasMessagesToGive)
      {
         if(Ide.HasMessagesToTakeIn) Ide.TakeInTheNextMessage();
         if(Ide.HasMessagesToGive) _editors.Handle(Ide.NextMessage());
         HeadlessWindow.DoWhatIsPending();
      }
   }

   ///<summary>The keys that the IDE was given, such as <c>+Ctrl +S -S -Ctrl</c>, where + is pressed and - released.</summary>
   private protected string KeysGivenToTheIde => string.Join(' ', Ide.Heard.OfType<MessageToIde.Key>().Select(it => (it.IsPressed ? "+" : "-") + NameOf(it)));

   static string NameOf(MessageToIde.Key key) => Avalonia.Win32.Input.KeyInterop.KeyFromVirtualKey(key.VirtualKey, 0) switch
   {
      Key.LeftCtrl or Key.RightCtrl => "Ctrl",
      Key.LeftShift or Key.RightShift => "Shift",
      Key.LeftAlt or Key.RightAlt => "Alt",
      var other => other.ToString()
   };

   IEmbeddedWindow IWindowsOfTheIde.Embed(Control content, nint window, Action<bool> focusChanged)
   {
      _shown = content;
      _focusChanged = focusChanged;
      _window.Content = content;
      return new WindowInMemory(this);
   }

   sealed class WindowInMemory(EditorsOfASimulatedIde editors) : IEmbeddedWindow
   {
      public void Dispose()
      {
         editors._window.Content = new Panel();
         editors._shown = null;
      }

      public void Fit() {}
      public void Focus() => editors._focusChanged(true);
      public Task ShowInFrontOfTheIde(Window window) => editors._window.ShowOwned(window);
   }
}
