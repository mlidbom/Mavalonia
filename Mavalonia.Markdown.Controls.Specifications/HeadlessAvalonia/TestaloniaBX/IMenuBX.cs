using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;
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
            List<List<string>> sections = [[]];
            foreach(var control in @this.TopLevel.GetVisibleDescendants<Control>())
               if(control is Separator) sections.Add([]);
               else if(texts.TryGetValue(control, out var text)) sections[^1].Add(text);
            return [..sections.Select(it => string.Join(", ", it))];
         }
      }

      ///<summary>The corner of the menu, from that of <paramref name="control"/>.</summary>
      internal Point PlaceFrom(Control control) => control.PointToClient(@this.TopLevel.PointToScreen(default));

      ///<summary>A picture of the menu as it is shown, without the window that it's open over.</summary>
      internal RenderedFrame RenderFrame()
      {
         HeadlessWindow.DoWhatIsPending();
         using var frame = @this.TopLevel.CaptureRenderedFrame()!;
         return new RenderedFrame(frame);
      }

      ///<summary>A menu is a window of its own.</summary>
      TopLevel TopLevel => TopLevel.GetTopLevel(@this.Items[0].Control)!;
   }
}
