using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>Otherwise all windows of all specifications would stay in memory until the process ends.</summary>
public class When_a_specification_leaves_a_window_open
{
   bool _isClosed;

   ValueTask Show()
   {
      var window = new Window();
      window.Closed += (_, _) => _isClosed = true;
      window.Show();
      return ValueTask.CompletedTask;
   }

   async ValueTask ShowAndFail()
   {
      await Show();
      throw new NotSupportedException();
   }

   [XF] public async Task it_is_closed_afterwards()
   {
      await UIThread.Run(Show);
      _isClosed.Must().BeTrue();
   }

   [XF] public async Task it_is_closed_afterwards_also_when_the_specification_fails()
   {
      await InvokingAsync(() => UIThread.Run(ShowAndFail)).Must().ThrowAsync<NotSupportedException>();
      _isClosed.Must().BeTrue();
   }
}
