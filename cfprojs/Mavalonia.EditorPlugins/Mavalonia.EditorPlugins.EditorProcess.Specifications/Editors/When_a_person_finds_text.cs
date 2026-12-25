using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_finds_text : EditorsOfASimulatedIde
{
   public When_a_person_finds_text() : base("one two three") {}

   FindBar Bar => Editor.GetVisualParent()!.GetVisualDescendants().OfType<FindBar>().Single();
   string? TextInTheBox => Bar.GetVisualDescendants().OfType<TextBox>().First().Text;

   [XFOnUIThread] public void the_bar_is_closed_at_first_and_Escape_and_Ctrl_and_S_go_to_the_IDE()
   {
      Press(PhysicalKey.Escape);
      Press(PhysicalKey.S, RawInputModifiers.Control);
      Bar.IsOpen.Must().BeFalse();
      KeysGivenToTheIde.Must().Be("+Escape -Escape +S -S");
   }

   public class with_Ctrl_and_F : When_a_person_finds_text
   {
      public with_Ctrl_and_F()
      {
         Press(PhysicalKey.F, RawInputModifiers.Control);
         Type("two");
      }

      [XFOnUIThread] public void what_is_typed_goes_to_the_bar_and_not_to_the_document()
      {
         TextInTheBox.Must().Be("two");
         Ide.Text.Must().Be("one two three");
      }

      [XFOnUIThread] public void the_IDE_is_given_none_of_the_keys_that_the_bar_uses()
      {
         Press(PhysicalKey.Enter);
         Press(PhysicalKey.F3);
         Press(PhysicalKey.Tab);
         Press(PhysicalKey.Escape);
         KeysGivenToTheIde.Must().Be("");
      }

      [XFOnUIThread] public void the_IDE_is_given_those_that_it_does_not()
      {
         Press(PhysicalKey.S, RawInputModifiers.Control);
         KeysGivenToTheIde.Must().Be("+S -S");
      }

      [XFOnUIThread] public void Ctrl_and_Z_undo_in_the_box_and_not_in_the_document()
      {
         Press(PhysicalKey.Z, RawInputModifiers.Control);
         TextInTheBox.Must().NotBe("two");
         KeysGivenToTheIde.Must().Be("");
      }

      [XFOnUIThread] public void Escape_goes_back_to_the_text()
      {
         Press(PhysicalKey.Escape);
         Type("2");
         Ide.Text.Must().Be("one 2 three");
      }

      [XFOnUIThread] public void typing_goes_on_in_the_box_after_the_keyboard_focus_has_been_elsewhere_in_the_IDE()
      {
         LoseTheKeyboardFocus();
         Tell(new MessageFromIde.Focus(SimulatedIde.Editor));
         Type("x");
         TextInTheBox.Must().Be("twox");
      }
   }
}
