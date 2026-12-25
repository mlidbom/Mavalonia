using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_clicks_a_link : EditorsOfASimulatedIde
{
   public When_a_person_clicks_a_link() : base("[a link that is long enough to be clicked](other.md:3)") {}

   static readonly Point InTheLink = new(60, 27);

   [XFOnUIThread] public void with_Ctrl_the_IDE_is_asked_for_where_it_leads()
   {
      Window.ClickHolding(PhysicalKey.ControlLeft, RawInputModifiers.Control, InTheLink);
      ExchangeMessages();
      Ide.Heard.Must().SequenceEqual([new MessageToIde.OpenFile(SimulatedIde.Editor, "other.md", 3, null)]);
   }

   [XFOnUIThread] public void without_Ctrl_nothing_is_opened()
   {
      Window.Click(InTheLink);
      ExchangeMessages();
      Ide.Heard.Must().BeEmpty();
   }
}
