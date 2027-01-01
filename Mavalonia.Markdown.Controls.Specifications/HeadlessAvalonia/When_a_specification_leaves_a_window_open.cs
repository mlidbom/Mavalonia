using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>Otherwise all windows of all specifications would stay in memory until the process ends.</summary>
public class When_a_specification_leaves_a_window_open
{
   Window? _window;

   ValueTask Show()
   {
      _window = new Window();
      _window.Show();
      return ValueTask.CompletedTask;
   }

   async ValueTask ShowAndFail()
   {
      await Show();
      throw new NotSupportedException();
   }

   async Task<bool> IsOpen()
   {
      var isOpen = false;
      await UIThread.Run(() =>
      {
         isOpen = _window!.IsVisible;
         return ValueTask.CompletedTask;
      });
      return isOpen;
   }

   [XF] public async Task it_is_closed_afterwards()
   {
      await UIThread.Run(Show);
      (await IsOpen()).Must().BeFalse();
   }

   [XF] public async Task it_is_closed_afterwards_also_when_the_specification_fails()
   {
      await InvokingAsync(() => UIThread.Run(ShowAndFail)).Must().ThrowAsync<NotSupportedException>();
      (await IsOpen()).Must().BeFalse();
   }
}
