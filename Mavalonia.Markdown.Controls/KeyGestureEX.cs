using Avalonia.Controls.Converters;
using Avalonia.Input;

namespace Mavalonia.Markdown.Controls;

static class KeyGestureEX
{
   ///<summary>The keys as the platform writes them, such as <c>Ctrl+Shift+8</c>. The Enter key is that, as it's written on it, and not Return, as Avalonia has it, but on a Mac.</summary>
   internal static string ToPlatformText(this KeyGesture @this)
   {
      var text = PlatformKeyGestureConverter.ToPlatformString(@this);
      return @this.Key == Key.Enter && !OperatingSystem.IsMacOS() ? text.Replace("Return", "Enter", StringComparison.Ordinal) : text;
   }
}
