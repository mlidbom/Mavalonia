using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>The menu that a <see cref="MarkdownView"/> has when the application gives it no other.</summary>
class MenuOfAMarkdownView : MenuMadeWhenItOpens
{
   readonly MarkdownView _view;

   internal MenuOfAMarkdownView(MarkdownView view) : base(view) => _view = view;

   private protected override Point PlaceBelowTheCaret => _view.CaretRectangle.BottomLeft;

   string? TargetOfTheLink => RequestedAt is {} point ? _view.TargetOfTheLinkAt(point) : null;

   private protected override MenuOpeningEventArgs MakeOurItems() => new(
      clipboard: ItemsOfTheClipboard(),
      selecting: [new MenuCommand("Select all", _view.SelectAll, _view.Hotkeys.SelectAll.FirstOrDefault()) { IsEnabled = _view.PlainText.Value.Length > 0 }]);

   IEnumerable<Control> ItemsOfTheClipboard()
   {
      yield return new MenuCommand("Copy", _view.Copy, _view.Hotkeys.Copy.FirstOrDefault()) { IsEnabled = _view.IsAnythingSelected };
      yield return new MenuCommand("Copy as markdown", _view.CopyAsMarkdown, _view.CopyAsMarkdownGesture) { IsEnabled = _view.IsAnythingSelected };
      if(TargetOfTheLink is {} target) yield return new MenuCommand("Copy link", () => _view.Clipboard.SetTextAsync(target));
   }
}
