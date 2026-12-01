using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls;

///<summary>Tells that the menu of a <see cref="MarkdownView"/> or a <see cref="MarkdownEditor"/> is opening, so that the application can add its own items to it.</summary>
public class MenuOpeningEventArgs : RoutedEventArgs
{
   internal MenuOpeningEventArgs(IList<Control> items) : base(MarkdownView.MenuOpeningEvent) => Items = items;

   ///<summary>The items that the menu is about to show, ours first. The application can add items anywhere in the list, such as a <see cref="Separator"/> followed by its own items at the end.</summary>
   ///<remarks>The menu makes its items anew each time it opens, so add them each time.</remarks>
   public IList<Control> Items { get; }
}
