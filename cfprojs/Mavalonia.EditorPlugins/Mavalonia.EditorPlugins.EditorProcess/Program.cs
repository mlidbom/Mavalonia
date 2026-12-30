using Avalonia;
using Avalonia.Threading;
using Mavalonia.EditorPlugins.EditorProcess.Embedding;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;

namespace Mavalonia.EditorPlugins.EditorProcess;

static class Program
{
   ///<summary>Shows editors in the windows of the IDE that started the process, until the IDE ends.</summary>
   ///<param name="arguments">None, or the folder to store the sizes of windows in, instead of the user's.</param>
   [STAThread]
   static void Main(string[] arguments)
   {
      using var ide = new IdeConnection(Console.OpenStandardInput(), Console.OpenStandardOutput());
      BuildAvaloniaApp().SetupWithoutStarting();
      var editors = new Editors(ide.Send, new WindowsOfTheIde(), arguments is [var folder] ? new WindowSizeStore(folder) : WindowSizeStore.ForCurrentUser);
      EndWithTheIde(ide.Run(message => Dispatcher.UIThread.Post(() => editors.Handle(message))));
      UIThreadWatch.Start();
      Dispatcher.UIThread.MainLoop(CancellationToken.None);
   }

   ///<summary>Ends the process at once, whatever the UI thread is doing: the IDE has the text, so there is nothing to save.</summary>
   static async void EndWithTheIde(Task connection)
   {
      await connection.ConfigureAwait(false);
      Environment.Exit(0);
   }

   static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<EditorApplication>()
                                                     .UsePlatformDetect()
                                                     .WithInterFont()
                                                     .LogToTrace();
}
