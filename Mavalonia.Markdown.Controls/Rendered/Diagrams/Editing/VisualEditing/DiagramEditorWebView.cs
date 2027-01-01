using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Platform;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>The page in Avalonia's web view, for which Microsoft Edge WebView2 Runtime shows it.</summary>
sealed class DiagramEditorWebView : IDiagramEditorPage
{
   readonly NativeWebView _webView = new() { AdapterPreference = [WebViewAdapterType.WebView2] }; // Without it, the web view would take the engine of the old Edge, which can't run the page.

   ///<param name="window">The one that it's to be in. It <see cref="IsSupportedIn"/> that.</param>
   internal DiagramEditorWebView(TopLevel window)
   {
      _webView.EnvironmentRequested += (_, environment) => ((WindowsWebView2EnvironmentRequestedEventArgs)environment).UserDataFolder = DiagramEditorFolders.EngineData;
      _webView.WebMessageReceived += (_, message) => MessageReceived?.Invoke(message.Body!);
      _webView.NavigationCompleted += (_, navigation) =>
      {
         if(!navigation.IsSuccess) Fail(DiagramEditorFailureKind.NotShown, $"{navigation.Request} couldn’t be loaded.");
      };
      _webView.ProcessTerminated += (_, termination) => Fail(DiagramEditorFailureKind.Stopped, termination.Reason);
      _webView.NewWindowRequested += (_, request) => request.Handled = true; // So none opens. A middle click on a link in the diagram requests one, which would load what is there from the network.
      _webView.PropertyChanged += (_, change) =>
      {
         if(change.Property == NativeWebView.AdapterInfoProperty) ReportUnavailability();
      };
      window.AddHandler(InputElement.GotFocusEvent, (_, focus) => ReleaseKeyboardFocus(window, focus), handledEventsToo: true); // AvaloniaEdit handles that of the source.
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
         _webView.Source = DiagramEditorFiles.GetPageAddress();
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

   public void Focus() => _webView.Focus();

   ///<summary>Avalonia's web view keeps the keyboard focus of Windows, and so gets all the keys, when another control in the window gets the focus, such as a button that asks something.</summary>
   void ReleaseKeyboardFocus(TopLevel window, FocusChangedEventArgs focus)
   {
      if(!ReferenceEquals(focus.Source, _webView)) NativeKeyboardFocus.ReclaimFor(window);
   }

   void ReportUnavailability()
   {
      if(_webView.AdapterInfo is DetailedWebViewAdapterInfo { UnavailableReason: {} reason } engine) Fail(engine.IsInstalled ? DiagramEditorFailureKind.NotShown : DiagramEditorFailureKind.EngineNotInstalled, reason);
   }

   void Fail(DiagramEditorFailureKind kind, string? details) => Failed?.Invoke(new DiagramEditorFailure(kind, details));
}
