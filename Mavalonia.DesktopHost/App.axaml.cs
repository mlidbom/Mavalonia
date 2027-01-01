using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Mavalonia.DesktopHost.Checks;

namespace Mavalonia.DesktopHost;

///<summary>The application in which a developer tries out the controls of this solution by hand.</summary>
class App : Application
{
   ///<summary>The argument before the markdown file that the editor starts with, in place of its sample.</summary>
   const string DocumentArgument = "--document";

   public override void Initialize() => AvaloniaXamlLoader.Load(this);

   public override void OnFrameworkInitializationCompleted()
   {
      if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
      {
         var window = desktop.Args?.FindFile(DocumentArgument) is {} document ? new MainWindow(File.ReadAllText(document)) : new MainWindow();
         desktop.MainWindow = window;
         if(desktop.Args?.Contains(TypingCheck.Argument) == true) new TypingCheck(window, desktop).RunWhenTheWindowOpens();
         Screenshot.AskedForBy(desktop.Args ?? [], window, desktop)?.TakeWhenTheWindowOpens();
      }

      base.OnFrameworkInitializationCompleted();
   }
}
