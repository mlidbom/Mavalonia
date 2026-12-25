using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.Specifications;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_switches_the_view : EditorsOfASimulatedIde
{
   const string SwitchInTheMenu = "Show Markdown source";

   ///<summary>The caret is in the bold text, after its first letter.</summary>
   public When_a_person_switches_the_view() : base("one **two** three") => PutTheCaretAt(7);

   void PressTheKeys() => Press(PhysicalKey.M, RawInputModifiers.Control | RawInputModifiers.Shift);

   MenuOfAControl OpenTheMenu()
   {
      Window.RightClick(new Point(60, 27));
      return new MenuOfAControl(Editor);
   }

   [XFOnUIThread] public void it_is_the_rendered_view_at_first() => Editor.ShowsSource.Must().BeFalse();

   [XFOnUIThread] public void the_menu_has_the_switch_without_a_check_mark_and_with_its_keys()
   {
      var menu = OpenTheMenu();
      menu.Shown.Must().Satisfy(it => it.Contains($"{SwitchInTheMenu} (Ctrl+Shift+M)"));
      menu.Checked.Must().Satisfy(it => !it.Contains(SwitchInTheMenu));
   }

   [XFOnUIThread] public void it_goes_to_the_IDE_when_it_may_be_the_second_stroke_of_a_shortcut()
   {
      Tell(new MessageFromIde.AwaitSecondStroke(true));
      PressTheKeys();
      Editor.ShowsSource.Must().BeFalse();
      KeysGivenToTheIde.Must().Be("+M -M");
   }

   public class with_Ctrl_Shift_and_M : When_a_person_switches_the_view
   {
      public with_Ctrl_Shift_and_M() => PressTheKeys();

      [XFOnUIThread] public void the_source_is_shown() => Editor.ShowsSource.Must().BeTrue();
      [XFOnUIThread] public void the_IDE_is_not_given_the_keys() => KeysGivenToTheIde.Must().Be("");
      [XFOnUIThread] public void the_menu_has_a_check_mark_beside_the_switch() => OpenTheMenu().Checked.Must().Satisfy(it => it.Contains(SwitchInTheMenu));

      [XFOnUIThread] public void what_is_typed_goes_to_the_same_place_in_the_text()
      {
         Type("x");
         Ide.Text.Must().Be("one **txwo** three");
      }

      [XFOnUIThread] public void one_undo_undoes_all_that_is_typed_without_a_break()
      {
         Type("abc");
         PutTheCaretAt(0);
         Type("d");
         Ide.UndoSteps.Must().SequenceEqual([1, 1, 1, 2]);
      }

      [XFOnUIThread] public void Ctrl_and_Z_go_to_the_IDE()
      {
         Type("x");
         Press(PhysicalKey.Z, RawInputModifiers.Control);
         KeysGivenToTheIde.Must().Be("+Z -Z");
         Editor.Document.Text.Must().Be("one **txwo** three");
      }

      [XFOnUIThread] public void the_source_has_the_colour_of_the_text_of_the_IDE()
      {
         Tell(new MessageFromIde.Appearance(IsDark: true, "#1E1F22", "#BCBEC4", 13));
         ((ISolidColorBrush)Editor.Foreground!).Color.Must().Be(Color.Parse("#BCBEC4"));
      }

      public class and_again : with_Ctrl_Shift_and_M
      {
         public and_again() => PressTheKeys();

         [XFOnUIThread] public void the_rendered_view_is_shown_with_the_caret_at_the_same_place_in_the_text()
         {
            Editor.ShowsSource.Must().BeFalse();
            Type("x");
            Ide.Text.Must().Be("one **txwo** three");
         }
      }
   }

   [XFOnUIThread] public async Task in_the_menu_the_source_is_shown_and_what_is_typed_goes_to_where_the_menu_was_opened()
   {
      var menu = OpenTheMenu();
      PutTheCaretAt(7);
      await menu.Choose(SwitchInTheMenu);
      Editor.ShowsSource.Must().BeTrue();
      Type("x");
      Ide.Text.Must().Be("one **txwo** three");
   }

   public class while_the_find_bar_has_the_focus : When_a_person_switches_the_view
   {
      public while_the_find_bar_has_the_focus()
      {
         Press(PhysicalKey.F, RawInputModifiers.Control);
         Type("three");
         PressTheKeys();
      }

      [XFOnUIThread] public void the_source_is_shown_and_has_the_focus_with_what_was_found_selected()
      {
         Editor.ShowsSource.Must().BeTrue();
         Type("3");
         Ide.Text.Must().Be("one **two** 3");
      }
   }
}
