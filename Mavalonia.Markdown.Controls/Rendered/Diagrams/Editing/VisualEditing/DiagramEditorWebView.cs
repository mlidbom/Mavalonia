using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>The page in Avalonia's web view, for which Microsoft Edge WebView2 Runtime shows it.</summary>
sealed class DiagramEditorWebView : IDiagramEditorPage
{
   readonly NativeWebView _webView = new() { AdapterPreference = [WebViewAdapterType.WebView2] }; // Without it, the web view would take the engine of the old Edge, which can't run the page.

   internal DiagramEditorWebView()
   {
      _webView.EnvironmentRequested += (_, environment) => ((WindowsWebView2EnvironmentRequestedEventArgs)environment).UserDataFolder = DiagramEditorFolders.EngineData;
      _webView.WebMessageReceived += (_, message) => MessageReceived?.Invoke(message.Body!);
      _webView.NavigationCompleted += (_, navigation) =>
      {
         if(!navigation.IsSuccess) Fail(DiagramEditorFailureKind.NotShown, $"{navigation.Request} couldn’t be loaded.");
      };
      _webView.ProcessTerminated += (_, termination) => Fail(DiagramEditorFailureKind.Stopped, termination.Reason);
      _webView.PropertyChanged += (_, change) =>
      {
         if(change.Property == NativeWebView.AdapterInfoProperty) ReportWhyItIsUnavailable();
      };
   }

   ///<summary>Whether <paramref name="window"/> can show a web page. One that exists only in memory can't.</summary>
   //todo: Only Windows has been tried. Find out what the web view needs on macOS and Linux, where a diagram can only be looked at, and its source edited, until then.
   internal static bool IsSupportedIn(TopLevel window) => window.TryGetPlatformHandle()?.HandleDescriptor == "HWND";

   public event Action<string>? MessageReceived;
   public event Action<DiagramEditorFailure>? Failed;

   public Control Control => _webView;

   public Color Background { set => _webView.Background = new ImmutableSolidColorBrush(value); }

   public void Load()
   {
      try
      {
         _webView.Source = DiagramEditorFiles.PageAddress;
      }
      catch(Exception exception) when(exception is IOException or UnauthorizedAccessException)
      {
         Fail(DiagramEditorFailureKind.NotShown, exception.Message);
      }
   }

   public async void Run(string script)
   {
      try
      {
         await _webView.InvokeScript(script);
      }
      catch(COMException exception) // The engine has stopped. An error in the script itself isn't told here.
      {
         Fail(DiagramEditorFailureKind.Stopped, exception.Message);
      }
   }

   void ReportWhyItIsUnavailable()
   {
      if(_webView.AdapterInfo is DetailedWebViewAdapterInfo { UnavailableReason: {} reason } engine) Fail(engine.IsInstalled ? DiagramEditorFailureKind.NotShown : DiagramEditorFailureKind.EngineNotInstalled, reason);
   }

   void Fail(DiagramEditorFailureKind kind, string? details) => Failed?.Invoke(new DiagramEditorFailure(kind, details));
}
