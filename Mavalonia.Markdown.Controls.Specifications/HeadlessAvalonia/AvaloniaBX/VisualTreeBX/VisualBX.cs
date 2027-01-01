using Avalonia;
using Avalonia.VisualTree;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;

static class VisualBX
{
   extension(Visual @this)
   {
      ///<summary>Those that are shown: that are visible, and in nothing that isn't.</summary>
      internal IEnumerable<T> GetVisibleDescendants<T>() where T : Visual => @this.GetVisualDescendants().OfType<T>().Where(it => it.IsEffectivelyVisible);
   }
}
