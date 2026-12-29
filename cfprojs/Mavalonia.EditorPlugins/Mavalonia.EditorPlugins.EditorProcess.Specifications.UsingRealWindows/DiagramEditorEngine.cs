using System.Net.Http.Json;
using System.Text.Json;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>Microsoft Edge WebView2 Runtime, which shows the page of the diagram editor, as one editor process uses it: with a folder of its own, so that it has nothing to do with others on the computer.</summary>
sealed class DiagramEditorEngine : IDisposable
{
   static readonly TimeSpan LongEnough = TimeSpan.FromMinutes(1);

   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-engine-");

   DiagramEditorPage? _page;

   internal DiagramEditorEngine() => Environment = new Dictionary<string, string>
                                                   {
                                                      ["WEBVIEW2_USER_DATA_FOLDER"] = _folder.FullName,
                                                      ["WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS"] = "--remote-debugging-port=0"
                                                   };

   public void Dispose()
   {
      _page?.Dispose();
      if(!EndsSoon()) throw new TimeoutException($"The engine still uses {_folder.FullName}.");
   }

   ///<summary>Whether all of the engine ends: it has files in its folder open until then.</summary>
   internal bool EndsSoon() => SpinWait.SpinUntil(TryDeleteFolder, LongEnough);

   ///<summary>The environment variables that the editor process has it by. The engine chooses the port on which it takes commands.</summary>
   ///<remarks>The engine ignores the arguments in a process that runs as an administrator, and takes them from a policy there: see <c>editor-plugins.yml</c>.</remarks>
   internal IReadOnlyDictionary<string, string> Environment { get; }

   ///<summary>What <see cref="WaitForPage"/> has waited for.</summary>
   internal DiagramEditorPage Page => _page!;

   ///<summary>Waits until the engine shows the page.</summary>
   internal async Task WaitForPage() => _page = await DiagramEditorPage.Connect(await WaitForPageAddress());

   async Task<Uri> WaitForPageAddress()
   {
      using var timeout = new CancellationTokenSource(LongEnough);
      using var http = new HttpClient();
      while(true)
      {
         if(FindPort() is {} port && await FindPageAddress(http, port, timeout.Token) is {} address) return address;

         await Task.Delay(50, timeout.Token);
      }
   }

   ///<summary>Null until the engine has written it.</summary>
   int? FindPort()
   {
      const int sharingViolation = unchecked((int)0x80070020);
      var file = new FileInfo(Path.Combine(_folder.FullName, "EBWebView", "DevToolsActivePort"));
      if(!file.Exists) return null;

      try
      {
         using var text = new StreamReader(file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
         return int.TryParse(text.ReadLine(), out var port) ? port : null;
      }
      catch(IOException exception) when(exception.HResult == sharingViolation) // The engine is writing it.
      {
         return null;
      }
   }

   static async Task<Uri?> FindPageAddress(HttpClient http, int port, CancellationToken timeout)
   {
      const string pageTitle = "Diagram"; // It has that only once it's loaded.
      try
      {
         var pages = await http.GetFromJsonAsync<JsonElement>(new Uri($"http://127.0.0.1:{port}/json"), timeout);
         return pages.EnumerateArray().Where(it => it.GetProperty("title").GetString() == pageTitle).Select(it => new Uri(it.GetProperty("webSocketDebuggerUrl").GetString()!)).FirstOrDefault();
      }
      catch(HttpRequestException exception) when(exception.HttpRequestError == HttpRequestError.ConnectionError) // Nothing listens on the port yet.
      {
         return null;
      }
   }

   bool TryDeleteFolder()
   {
      _folder.Refresh();
      if(!_folder.Exists) return true;

      try
      {
         _folder.Delete(recursive: true);
         return true;
      }
      catch(Exception exception) when(exception is IOException or UnauthorizedAccessException)
      {
         Thread.Sleep(50);
         return false;
      }
   }
}
