using Avalonia;

namespace Mavalonia.DesktopHost;

static class Program
{
   ///<summary>Has a <see cref="HeskLauncher"/> run the application with the other arguments.</summary>
   const string OnHeskArgument = "--on-a-hesk";

   [STAThread]
   public static int Main(string[] arguments)
   {
      if(!arguments.Contains(OnHeskArgument)) return BuildAvaloniaApp().StartWithClassicDesktopLifetime(arguments);

      if(!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException($"{OnHeskArgument} works only on Windows.");

      return new HeskLauncher([..arguments.Where(it => it != OnHeskArgument)]).RunApplication();
   }

   ///<summary>The XAML previewer finds this method by its name.</summary>
   // ReSharper disable once MemberCanBePrivate.Global
   public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>()
                                                            .UsePlatformDetect()
                                                            .WithInterFont()
                                                            .LogToTrace();
}
