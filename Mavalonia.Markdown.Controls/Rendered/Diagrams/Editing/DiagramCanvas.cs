using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

//wip: An experiment, on the topic "Edit a Mermaid diagram visually, in a window opened from Mavalonia's editor". Its page is to come from our fork of Visimer.
///<summary>Shows the diagram that a source describes, for a person to edit by clicking, dragging and typing in it. Visimer does that, in a web page.</summary>
sealed class DiagramCanvas : Decorator
{
   static readonly Uri Page = new(Path.Combine(AppContext.BaseDirectory, "Mavalonia.DiagramCanvas", "page.html"));

   readonly NativeWebView _page = new();

   ///<summary>What the page shows, or is to show once it's loaded.</summary>
   string _source = "";

   (string Theme, Color Background) _looks;
   bool _isLoaded;

   ///<summary>Ends when the page has told what became of the label being typed. Null while nobody waits for that.</summary>
   TaskCompletionSource<bool>? _labelFinished;

   internal DiagramCanvas()
   {
      Child = _page;
      _page.EnvironmentRequested += (_, environment) =>
      {
         if(environment is WindowsWebView2EnvironmentRequestedEventArgs windows) windows.UserDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Mavalonia", "DiagramCanvas");
      };
      _page.WebMessageReceived += (_, message) => Receive(JsonElement.Parse(message.Body!));
      _page.Source = Page;
   }

   ///<summary>Whether a web page can be shown in <paramref name="topLevel"/>. Not in one that exists only in memory.</summary>
   //todo: Also find out whether Edge's engine is installed, and what macOS and Linux need. Only Windows has been tried.
   internal static bool IsSupportedIn(TopLevel topLevel) => topLevel.TryGetPlatformHandle()?.HandleDescriptor == "HWND";

   ///<summary>Tells the source of the diagram that the person has made of the one that was shown.</summary>
   internal event Action<string>? SourceEdited;

   internal event Action? UndoRequested;
   internal event Action? RedoRequested;
   internal event Action? AcceptRequested;
   internal event Action? CancelRequested;

   internal void Show(string source, MarkdownAppearance appearance)
   {
      ShowLooks((appearance.IsDark ? "dark" : "default", ((ImmutableSolidColorBrush)appearance.BackgroundOfDiagrams).Color));
      if(source == _source) return;

      _source = source;
      if(_isLoaded) Run($"diagramCanvas.setSource({JsonSerializer.Serialize(source)})").SurfaceExceptions();
   }

   void ShowLooks((string Theme, Color Background) looks)
   {
      if(looks == _looks) return;

      _looks = looks;
      _page.Background = new ImmutableSolidColorBrush(looks.Background);
      if(_isLoaded) Run($"diagramCanvas.setLooks({LooksForThePage})").SurfaceExceptions();
   }

   string LooksForThePage => $"'{_looks.Theme}', '#{_looks.Background.R:x2}{_looks.Background.G:x2}{_looks.Background.B:x2}'";

   ///<summary>Has what the person is typing in the diagram, if they are, become a part of the source, and tells that as another edit.</summary>
   ///<returns>False when it can't be a part of it. The diagram then says why, and the person can go on typing.</returns>
   internal async Task<bool> TryFinishLabel()
   {
      if(!_isLoaded) return true;

      if(_labelFinished is {} already) return await already.Task;

      var finished = _labelFinished = new TaskCompletionSource<bool>(); // The page may tell the end of it before the script has returned.
      await Run("diagramCanvas.finishLabel()");
      return await finished.Task;
   }

   void EndTheLabel(string source, bool isWritten)
   {
      TellOfAnEdit(source);
      var finished = _labelFinished!;
      _labelFinished = null;
      finished.SetResult(isWritten);
   }

   Task Run(string script) => _page.InvokeScript(script);

   void Receive(JsonElement message)
   {
      switch(message.GetProperty("kind").GetString())
      {
         case "loaded":
            _isLoaded = true;
            Run($"diagramCanvas.open({JsonSerializer.Serialize(_source)}, {LooksForThePage})").SurfaceExceptions();
            break;
         case "edited": TellOfAnEdit(message.GetProperty("source").GetString()!); break;
         case "finished": EndTheLabel(message.GetProperty("source").GetString()!, message.GetProperty("isWritten").GetBoolean()); break;
         case "undo": UndoRequested?.Invoke(); break;
         case "redo": RedoRequested?.Invoke(); break;
         case "accept": AcceptRequested?.Invoke(); break;
         case "cancel": CancelRequested?.Invoke(); break;
      }
   }

   void TellOfAnEdit(string source)
   {
      if(source == _source) return;

      _source = source;
      SourceEdited?.Invoke(source);
   }
}
