using Avalonia;
using Avalonia.Styling;
using Avalonia.Themes.Fluent;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>The Avalonia application that the editors are in. It has no window of its own.</summary>
sealed class EditorApplication : Application
{
   public override void Initialize()
   {
      Styles.Add(new FluentTheme());
      RequestedThemeVariant = ThemeVariant.Light;
   }
}
