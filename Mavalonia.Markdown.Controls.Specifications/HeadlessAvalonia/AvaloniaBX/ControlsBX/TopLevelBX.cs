using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.ControlsBX;

static class TopLevelBX
{
   extension(TopLevel @this)
   {
      ///<summary>
      /// This, and the <see cref="TopLevel"/> of each <see cref="Popup"/> that is open over it, or over another popup of it.<br/>
      /// A popup that the application has drawn inside the window has none of its own.
      ///</summary>
      internal IEnumerable<TopLevel> GetSelfAndOpenedPopups()
      {
         return @this.OpenedPopups.SelectMany(GetSelfAndNestedPopups).Select(it => TopLevel.GetTopLevel(it.Child)!).Prepend(@this).Distinct();

         static IEnumerable<Popup> GetSelfAndNestedPopups(Popup popup) => popup.OpenedPopups.SelectMany(GetSelfAndNestedPopups).Prepend(popup);
      }
   }
}
