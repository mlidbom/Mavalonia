using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Converters;
using Avalonia.Headless;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>A menu of one of our controls: the one that it has when the application gives it no other, unless another is given.</summary>
class MenuOfAControl
{
   readonly Control _control;
   readonly MenuFlyout _menu;

   internal MenuOfAControl(Control control) : this(control, (MenuFlyout)control.ContextFlyout!) {}

   ///<param name="control">The control.</param>
   ///<param name="menu">Another menu of it than the one that the right button opens.</param>
   internal MenuOfAControl(Control control, MenuFlyout menu)
   {
      _control = control;
      _menu = menu;
   }

   internal bool IsOpen => _menu.IsOpen;

   ///<summary>The corner of the menu, from that of the control.</summary>
   internal Point Place => _control.PointToClient(_menu.Popup.Child!.PointToScreen(default));

   internal void Close() => _menu.Hide();

   ///<summary>A picture of the menu as it is shown.</summary>
   internal RenderedFrame RenderFrame()
   {
      HeadlessWindow.DoWhatIsPending();
      using var frame = TopLevel.GetTopLevel(_menu.Popup.Child)!.CaptureRenderedFrame()!;
      return new RenderedFrame(frame);
   }

   ///<summary>Those that are seen.</summary>
   IEnumerable<MenuItem> Items => ItemsAndSeparators.OfType<MenuItem>();

   ///<summary>Those that are seen, in their order.</summary>
   IEnumerable<Control> ItemsAndSeparators => _menu.Popup.Child!.GetVisualDescendants().OfType<Control>().Where(it => it is MenuItem { IsEffectivelyVisible: true, Bounds: { Width: > 50, Height: > 10 } } or Separator { IsEffectivelyVisible: true });

   ///<summary>What a person sees in the menu, by section: the items between each two separators, one after the other.</summary>
   internal IReadOnlyList<string> Sections
   {
      get
      {
         List<List<string>> sections = [[]];
         foreach(var it in ItemsAndSeparators)
            if(it is MenuItem item) sections[^1].Add($"{item.Header}");
            else sections.Add([]);
         return [..sections.Select(it => string.Join(", ", it))];
      }
   }

   ///<summary>What a person sees in the menu: each item, with the keys that do the same.</summary>
   ///<remarks>The keys are told as the menu tells them: as the platform does, such as <c>8</c> for <see cref="Avalonia.Input.Key.D8"/>.</remarks>
   internal IReadOnlyList<string> Shown => [..Items.Select(it => it.InputGesture is {} keys ? $"{it.Header} ({PlatformKeyGestureConverter.ToPlatformString(keys)})" : $"{it.Header}")];

   ///<summary>Those that are shown with a check mark: that are on.</summary>
   internal IReadOnlyList<string> Checked => [..Items.Where(it => it.IsChecked).Select(it => $"{it.Header}")];

   ///<summary>What a person can choose now.</summary>
   internal IReadOnlyList<string> Choices => [..Items.Where(it => it.IsEnabled).Select(it => $"{it.Header}")];

   ///<summary>What a person sees in the menu that the item opens beside it, once that is opened by each of <paramref name="path"/> in turn.</summary>
   internal IReadOnlyList<string> ShownIn(params string[] path) => [..OpenSubmenu(path).Items.OfType<MenuItem>().Select(it => $"{it.Header}")];

   ///<summary>Does what a click on an item does that is in the menu that the items of <paramref name="path"/> open beside them.</summary>
   internal void ChooseIn(string[] path, string header)
   {
      OpenSubmenu(path).Items.OfType<MenuItem>().Single(it => it.IsEnabled && (string?)it.Header == header).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
      Close();
      HeadlessWindow.DoWhatIsPending();
   }

   MenuItem OpenSubmenu(string[] path)
   {
      ItemsControl? items = null;
      foreach(var header in path)
      {
         var item = (items?.Items.OfType<MenuItem>() ?? Items).Single(it => it.IsEnabled && (string?)it.Header == header);
         item.IsSubMenuOpen = true;
         HeadlessWindow.DoWhatIsPending();
         items = item;
      }

      return (MenuItem)items!;
   }

   ///<summary>Does what a click on the item does: what the item is for, and closes the menu.</summary>
   internal async Task Choose(string header)
   {
      Items.Single(it => it.IsEnabled && (string?)it.Header == header).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
      Close();
      await Task.Yield();
      Dispatcher.UIThread.RunJobs();
   }
}
