using Avalonia;
using Avalonia.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.SystemBX.CollectionsBX.GenericBX;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.TestaloniaBX;

static class IMenuBX
{
   extension(IMenu @this)
   {
      ///<summary>The text of each item, with the keys that do the same.</summary>
      internal IReadOnlyList<string> Shown => [..@this.Items.Select(it => it.Shortcut is {} keys ? $"{it.Text} ({keys})" : it.Text)];

      ///<summary>The texts of the items that have a check mark: that are on.</summary>
      internal IReadOnlyList<string> Checked => [..@this.Items.Where(it => it.IsChecked).Select(it => it.Text)];

      ///<summary>The texts of the items that a person can choose now.</summary>
      internal IReadOnlyList<string> Choices => [..@this.Items.Where(it => it.IsEnabled).Select(it => it.Text)];

      ///<summary>The texts of the items between each two separators, one after the other.</summary>
      internal IReadOnlyList<string> Sections
      {
         get
         {
            var texts = @this.Items.ToDictionary(Control (it) => it.Control, it => it.Text);
            return [..@this.TopLevel.GetVisibleDescendants<Control>()
                           .Where(it => it is Separator || texts.ContainsKey(it))
                           .SplitAt(it => it is Separator)
                           .Select(section => string.Join(", ", section.Select(it => texts[it])))];
         }
      }

      ///<summary>The corner of the menu, from that of <paramref name="control"/>.</summary>
      internal Point PlaceFrom(Control control) => control.PointToClient(@this.TopLevel.PointToScreen(default));

      ///<summary>A picture of the menu as it is shown, without the window that it's open over.</summary>
      internal RenderedFrame RenderFrame() => HeadlessWindow.Around(@this.TopLevel).RenderFrame();

      ///<summary>A menu is a window of its own.</summary>
      TopLevel TopLevel => TopLevel.GetTopLevel(@this.Items[0].Control)!;
   }
}
