using Avalonia;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>The Avalonia application that specifications run in. Its windows exist only in memory, on an <see cref="IDesktop"/>. There, each window, dialog, menu and tooltip is a window of its own, and behaves as on Windows.</summary>
class HeadlessApplication : Application
{
   public override void Initialize()
   {
      Styles.Add(new FluentTheme());
      RequestedThemeVariant = ThemeVariant.Light;
   }

   ///<summary>The headless platform finds this method by its name.</summary>
   // ReSharper disable once UnusedMember.Global
   public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<HeadlessApplication>()
                                                            .UseSkia()
                                                            .UseTestalonia()
                                                            .WithInterFont();
}
