using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

///<summary>A document of Rider's can have line feeds alone, whatever its file has. One of Visual Studio's has those of its file.</summary>
public abstract class When_a_person_writes_a_line_break(string text, string lineBreak) : EditorsOfASimulatedIde(text, lineBreak)
{
   void InTheSourceView()
   {
      Editor.ShowsSource = true;
      Editor.FocusTheView();
   }

   ///<summary>The text of the IDE's document after Enter and an x at <paramref name="offset"/>. The editor's is the same.</summary>
   string AfterEnterAndAnXAt(int offset)
   {
      PutTheCaretAt(offset);
      Press(PhysicalKey.Enter);
      Type("x");
      Editor.Document.Text.Must().Be(Ide.Text);
      return Ide.Text;
   }

   public class in_a_text_without_any_for_an_IDE_that_has_line_feeds() : When_a_person_writes_a_line_break("one", "\n")
   {
      [XFOnUIThread] public void it_is_a_line_feed_in_the_rendered_view() => AfterEnterAndAnXAt(3).Must().Be("one\n\nx");

      [XFOnUIThread] public void it_is_a_line_feed_in_the_source_view()
      {
         InTheSourceView();
         AfterEnterAndAnXAt(3).Must().Be("one\nx");
      }

      [XFOnUIThread] public async Task they_are_line_feeds_in_what_is_pasted_in_the_source_view()
      {
         InTheSourceView();
         PutTheCaretAt(3);
         await Window.PutOnTheClipboard("\r\ntwo\rthree\nfour");
         await Editor.Paste();
         ExchangeMessages();
         new[] { Ide.Text, Editor.Document.Text }.Must().SequenceEqual(["one\ntwo\nthree\nfour", "one\ntwo\nthree\nfour"]);
      }
   }

   public class in_a_text_without_any_for_an_IDE_that_has_those_of_Windows() : When_a_person_writes_a_line_break("one", "\r\n")
   {
      [XFOnUIThread] public void it_is_that_of_Windows_in_the_rendered_view() => AfterEnterAndAnXAt(3).Must().Be("one\r\n\r\nx");

      [XFOnUIThread] public void it_is_that_of_Windows_in_the_source_view()
      {
         InTheSourceView();
         AfterEnterAndAnXAt(3).Must().Be("one\r\nx");
      }
   }

   public class in_a_text_that_has_several_kinds() : When_a_person_writes_a_line_break("one\r\n\r\ntwo\n\nthree\n", "\r\n")
   {
      [XFOnUIThread] public void those_that_were_there_stay_as_they_are() => AfterEnterAndAnXAt(10).Must().Be("one\r\n\r\ntwo\r\n\r\nx\n\nthree\n");
   }
}
