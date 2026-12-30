using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_the_IDE_has_told_how_high_a_diff_may_be : EditorsOfASimulatedIde
{
   const int EditorInAnotherTab = SimulatedIde.Editor + 1;

   public When_the_IDE_has_told_how_high_a_diff_may_be() : base("text") => Tell(new MessageFromIde.MaxDiffLines(10));

   MarkdownEditor EditorIn(int tab)
   {
      Tell(new MessageFromIde.Show(tab, 1));
      return Editor;
   }

   [XFOnUIThread] public void every_editor_has_that_limit_also_one_that_is_opened_later()
   {
      Tell(new MessageFromIde.Open(EditorInAnotherTab, "text", "\n"));
      EditorIn(SimulatedIde.Editor).MaxDiffLines.Must().Be(10);
      EditorIn(EditorInAnotherTab).MaxDiffLines.Must().Be(10);
   }

   [XFOnUIThread] public void there_is_none_once_the_IDE_has_told_so()
   {
      Tell(new MessageFromIde.MaxDiffLines(null));
      Editor.MaxDiffLines.Must().BeNull();
   }
}

public class When_the_IDE_has_not_told_how_high_a_diff_may_be() : EditorsOfASimulatedIde("text")
{
   [XFOnUIThread] public void it_is_25_lines_at_most() => Editor.MaxDiffLines.Must().Be(25);
}
