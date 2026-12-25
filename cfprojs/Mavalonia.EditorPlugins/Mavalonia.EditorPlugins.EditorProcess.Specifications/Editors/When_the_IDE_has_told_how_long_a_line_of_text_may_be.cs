using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

///<summary>In a window that is about 110 characters wide.</summary>
public class When_the_IDE_has_told_how_long_a_line_of_text_may_be : EditorsOfASimulatedIde
{
   const int EditorInAnotherTab = SimulatedIde.Editor + 1;
   static readonly string LongText = string.Concat(Enumerable.Repeat("He went up to the old house and rang its bell. ", 8)).TrimEnd();

   public When_the_IDE_has_told_how_long_a_line_of_text_may_be() : base(LongText) => Tell(new MessageFromIde.MaxLineLength(40));

   int EndOfTheFirstLine
   {
      get
      {
         Window.RenderFrame();
         PutTheCaretAt(0);
         Press(PhysicalKey.End);
         return Editor.Selection.Caret;
      }
   }

   void OpenAnotherTab() => Tell(new MessageFromIde.Open(EditorInAnotherTab, LongText, "\n"));

   MarkdownEditor EditorIn(int tab)
   {
      Tell(new MessageFromIde.Show(tab, 1));
      return Editor;
   }

   [XFOnUIThread] public void a_line_of_the_rendered_view_is_about_that_long() => EndOfTheFirstLine.Must().Satisfy(it => it is >= 30 and <= 45);

   [XFOnUIThread] public void a_line_of_the_source_is_as_long_as_the_tab_is_wide()
   {
      Editor.ShowsSource = true;
      EndOfTheFirstLine.Must().BeGreaterThan(60);
   }

   [XFOnUIThread] public void an_editor_that_is_opened_later_has_the_limit_too()
   {
      OpenAnotherTab();
      EditorIn(EditorInAnotherTab).MaxLineLength.Must().Be(40);
   }

   [XFOnUIThread] public void every_open_editor_gets_another_limit_when_the_IDE_tells_one()
   {
      OpenAnotherTab();
      Tell(new MessageFromIde.MaxLineLength(60));
      EditorIn(EditorInAnotherTab).MaxLineLength.Must().Be(60);
      EditorIn(SimulatedIde.Editor).MaxLineLength.Must().Be(60);
   }

   [XFOnUIThread] public void a_line_is_as_long_as_the_tab_is_wide_once_the_IDE_has_told_that_there_is_no_limit()
   {
      Tell(new MessageFromIde.MaxLineLength(null));
      EndOfTheFirstLine.Must().BeGreaterThan(60);
   }
}

public class When_the_IDE_has_not_told_how_long_a_line_of_text_may_be() : EditorsOfASimulatedIde("text")
{
   [XFOnUIThread] public void there_is_no_limit() => Editor.MaxLineLength.Must().BeNull();
}
