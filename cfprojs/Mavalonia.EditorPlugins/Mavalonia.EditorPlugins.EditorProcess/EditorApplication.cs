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
      LeaveUndoingToTheIde();
   }

   ///<summary>Ctrl+Z and Ctrl+Y are then keys that the editors don't use, which go to the IDE. Its document has the undo of the text.</summary>
   void LeaveUndoingToTheIde()
   {
      var keys = PlatformSettings!.HotkeyConfiguration;
      keys.Undo.Clear();
      keys.Redo.Clear();
   }
}
