using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.TestaloniaBX;

static class IDesktopBX
{
   extension(IDesktop @this)
   {
      ///<summary>Whether <see cref="IDesktop.GetOpenMenu"/> returns a menu, rather than throwing.</summary>
      internal bool IsMenuOpen => @this.TopLevels.OfType<PopupRoot>().Any(it => it.GetVisualDescendants().OfType<MenuBase>().Any());
   }
}
