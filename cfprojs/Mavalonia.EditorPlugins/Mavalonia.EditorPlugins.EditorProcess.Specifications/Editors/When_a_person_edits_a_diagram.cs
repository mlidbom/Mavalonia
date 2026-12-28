using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Texts;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_edits_a_diagram : EditorsOfASimulatedIde
{
   const string Source = "graph TD\nab --> cd";
   const string Changed = "graph TD\nab --> ef";

   static string DocumentWith(string source) => $"```mermaid\n{source}\n```\n\nafter";

   readonly DiagramWindowAsSeen _window;

   public When_a_person_edits_a_diagram() : base(DocumentWith(Source)) => _window = ClickTheLink();

   ///<summary>The link is at the top of the diagram, somewhere on the line of its type.</summary>
   DiagramWindowAsSeen ClickTheLink()
   {
      Window.RenderFramesUntil(IsOpenAfterClickingAlongTheLine);
      return new DiagramWindowAsSeen(Window.OwnedWindows.Single());

      bool IsOpenAfterClickingAlongTheLine()
      {
         for(var x = 100; x < 400 && Window.OwnedWindows.Count == 0; x += 10)
         {
            var point = new Point(x, 32);
            Window.MoveThePointerTo(point);
            Window.Click(point);
         }

         return Window.OwnedWindows.Count > 0;
      }
   }

   [XFOnUIThread] public void the_window_has_its_source() => _window.Source.Must().Be(Source);

   public class and_accepts_it : When_a_person_edits_a_diagram
   {
      public and_accepts_it()
      {
         _window.Write(Changed).Press(PhysicalKey.Enter, RawInputModifiers.Control);
         ExchangeMessages();
      }

      [XFOnUIThread] public void the_document_of_the_IDE_has_it() => Ide.Text.Must().Be(DocumentWith(Changed));
      [XFOnUIThread] public void one_undo_undoes_all_of_it() => Ide.UndoSteps.Distinct().Must().HaveCount(1);
      [XFOnUIThread] public void the_IDE_is_given_none_of_the_keys() => KeysGivenToTheIde.Must().Be("");
   }

   public class and_accepts_it_while_the_tab_is_hidden : When_a_person_edits_a_diagram
   {
      [XFOnUIThread] public void the_document_of_the_IDE_has_it()
      {
         HideTheEditor();
         _window.Write(Changed).Click("OK");
         ExchangeMessages();
         Ide.Text.Must().Be(DocumentWith(Changed));
      }
   }

   public class and_accepts_it_once_the_document_has_changed_in_the_IDE : When_a_person_edits_a_diagram
   {
      [XFOnUIThread] public void the_document_of_the_IDE_has_both()
      {
         Ide.Change(new Replacement(0, 0, "before\n\n"));
         ExchangeMessages();
         _window.Write(Changed).Click("OK");
         ExchangeMessages();
         Ide.Text.Must().Be($"before\n\n{DocumentWith(Changed)}");
      }
   }

   public class and_closes_the_tab_before_accepting_it : When_a_person_edits_a_diagram
   {
      [XFOnUIThread] public void the_window_says_that_the_diagram_is_gone()
      {
         Tell(new MessageFromIde.Close(SimulatedIde.Editor));
         _window.Write(Changed).Click("OK");
         _window.Says!.StartsWith("The diagram is no longer in the text", StringComparison.Ordinal).Must().BeTrue();
      }
   }

   public class and_clicks_the_link_again : When_a_person_edits_a_diagram
   {
      [XFOnUIThread] public void no_other_window_opens()
      {
         _window.Write(Changed);
         ClickTheLink().Source.Must().Be(Changed);
      }
   }
}
