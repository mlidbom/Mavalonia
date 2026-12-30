using Avalonia.Media;
using Avalonia.Media.Immutable;
using Avalonia.Styling;

namespace Mavalonia.Markdown.Controls.Differences;

///<summary>A colour that is another in a dark theme than in a light one.</summary>
sealed class ThemeBrush(string light, string dark)
{
   readonly IBrush _light = new ImmutableSolidColorBrush(Color.Parse(light));
   readonly IBrush _dark = new ImmutableSolidColorBrush(Color.Parse(dark));

   internal IBrush GetFor(ThemeVariant? theme) => GetFor(theme.IsDark);
   internal IBrush GetFor(bool isDark) => isDark ? _dark : _light;
}
