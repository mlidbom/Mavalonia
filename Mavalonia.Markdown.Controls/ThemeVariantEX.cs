using Avalonia.Styling;

namespace Mavalonia.Markdown.Controls;

static class ThemeVariantEX
{
   extension(ThemeVariant? @this)
   {
      ///<summary>Whether it's the dark theme, or an application's own that is made from that. There is no theme while a control isn't in a window.</summary>
      internal bool IsDark => @this is not null && (@this == ThemeVariant.Dark || @this.InheritVariant.IsDark);
   }
}
