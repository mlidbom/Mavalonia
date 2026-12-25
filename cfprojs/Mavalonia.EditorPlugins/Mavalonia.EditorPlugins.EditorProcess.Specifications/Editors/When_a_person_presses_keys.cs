using Avalonia;
using Avalonia.Input;
using Avalonia.Win32.Input;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

///<summary>The IDE sees no key pressed in an editor but for those that it's given.</summary>
public class When_a_person_presses_keys : EditorsOfASimulatedIde
{
   public When_a_person_presses_keys() : base("one two") {}

   ///<summary>Presses keys as a person does: a modifier key is a key of its own, pressed before the others and released after them.</summary>
   ///<param name="keys">Such as <c>+Ctrl +S -S -Ctrl</c>, where + is pressed and - released.</param>
   void PressAndRelease(string keys)
   {
      var modifiers = RawInputModifiers.None;
      foreach(var key in keys.Split(' '))
      {
         var isPressed = key[0] == '+';
         var (physical, modifier) = key[1..] switch
         {
            "Ctrl" => (PhysicalKey.ControlLeft, RawInputModifiers.Control),
            "Shift" => (PhysicalKey.ShiftLeft, RawInputModifiers.Shift),
            "Alt" => (PhysicalKey.AltLeft, RawInputModifiers.Alt),
            "AltGr" => (PhysicalKey.AltRight, RawInputModifiers.Alt),
            var name => (Enum.Parse<PhysicalKey>(name), RawInputModifiers.None)
         };
         modifiers = isPressed ? modifiers | modifier : modifiers & ~modifier;
         if(isPressed) Window.PressDown(physical, modifiers);
         else Window.LetGo(physical, modifiers);
      }

      ExchangeMessages();
   }

   [XFOnUIThread] public void one_that_the_editor_does_not_use_is_given_to_the_IDE_with_its_modifier_key()
   {
      PressAndRelease("+Ctrl +S -S -Ctrl");
      KeysGivenToTheIde.Must().Be("+Ctrl +S -S -Ctrl");
   }

   [XFOnUIThread] public void one_that_the_editor_uses_is_not_given_to_the_IDE_nor_is_its_modifier_key()
   {
      PressAndRelease("+Ctrl +B -B -Ctrl");
      KeysGivenToTheIde.Must().Be("");
   }

   [XFOnUIThread] public void one_that_types_text_is_not_given_to_the_IDE()
   {
      PressAndRelease("+X -X +Shift +X -X -Shift");
      KeysGivenToTheIde.Must().Be("");
   }

   [XFOnUIThread] public void Escape_is_given_to_the_IDE()
   {
      PressAndRelease("+Escape -Escape");
      KeysGivenToTheIde.Must().Be("+Escape -Escape");
   }

   [XFOnUIThread] public void Ctrl_and_Tab_are_given_to_the_IDE_with_the_release_of_Ctrl_when_it_comes()
   {
      PressAndRelease("+Ctrl +Tab -Tab +Tab -Tab");
      KeysGivenToTheIde.Must().Be("+Ctrl +Tab -Tab +Tab -Tab");
      PressAndRelease("-Ctrl");
      KeysGivenToTheIde.Must().Be("+Ctrl +Tab -Tab +Tab -Tab -Ctrl");
   }

   [XFOnUIThread] public void Alt_and_a_letter_are_given_to_the_IDE()
   {
      PressAndRelease("+Alt +F -F -Alt");
      KeysGivenToTheIde.Must().Be("+Alt +F -F -Alt");
   }

   ///<summary>Windows would type a character for it in the layouts that have one for AltGr and the letter, as it takes Ctrl and Alt for AltGr.</summary>
   [XFOnUIThread] public void Ctrl_and_the_left_Alt_key_and_a_letter_are_given_to_the_IDE()
   {
      PressAndRelease("+Ctrl +Alt +S -S -Alt -Ctrl");
      KeysGivenToTheIde.Must().Be("+Ctrl +Alt +S -S -Alt -Ctrl");
   }

   ///<summary>Windows says that Ctrl is pressed too.</summary>
   [XFOnUIThread] public void AltGr_and_a_key_that_types_text_are_not_given_to_the_IDE()
   {
      PressAndRelease("+Ctrl +AltGr +S -S -Ctrl -AltGr");
      KeysGivenToTheIde.Must().Be("");
   }

   [XFOnUIThread] public void Shift_twice_is_given_to_the_IDE()
   {
      PressAndRelease("+Shift -Shift +Shift -Shift");
      KeysGivenToTheIde.Must().Be("+Shift -Shift +Shift -Shift");
   }

   ///<summary>Or Rider would take it for Shift twice, and search everywhere.</summary>
   [XFOnUIThread] public void Shift_for_two_capital_letters_is_not_given_to_the_IDE()
   {
      PressAndRelease("+Shift +A -A -Shift +Shift +B -B -Shift");
      KeysGivenToTheIde.Must().Be("");
   }

   [XFOnUIThread] public void a_modifier_key_that_is_held_down_until_it_repeats_is_given_once()
   {
      PressAndRelease("+Ctrl +Ctrl +Ctrl +S -S -Ctrl");
      KeysGivenToTheIde.Must().Be("+Ctrl +S -S -Ctrl");
   }

   [XFOnUIThread] public void two_modifier_keys_are_given_in_the_order_they_are_pressed()
   {
      PressAndRelease("+Shift +Ctrl +F -F -Ctrl -Shift");
      KeysGivenToTheIde.Must().Be("+Shift +Ctrl +F -F -Ctrl -Shift");
   }

   [XFOnUIThread] public void Ctrl_for_a_click_is_not_given_to_the_IDE()
   {
      Window.ClickHolding(PhysicalKey.ControlLeft, RawInputModifiers.Control, new Point(100, 100));
      ExchangeMessages();
      KeysGivenToTheIde.Must().Be("");
   }

   [XFOnUIThread] public void the_modifier_keys_that_are_down_are_told_with_each_key()
   {
      PressAndRelease("+Ctrl +Shift +F -F");
      Ide.Heard.OfType<MessageToIde.Key>().Select(it => (it.Control, it.Shift)).Must().SequenceEqual([(true, false), (true, true), (true, true), (true, true)]);
   }

   public class while_the_IDE_may_wait_for_the_second_stroke_of_a_shortcut : When_a_person_presses_keys
   {
      ///<summary>What the key right of the comma types, which differs between keyboard layouts.</summary>
      static string? CharacterOfThePeriodKey => KeyboardLayout.CharacterOf(KeyInterop.VirtualKeyFromKey(Key.OemPeriod))?.ToString();

      public while_the_IDE_may_wait_for_the_second_stroke_of_a_shortcut() =>
         Tell(new MessageFromIde.FirstStrokes([new KeyStroke('K', null, Control: true, Alt: false, Shift: false), new KeyStroke(null, CharacterOfThePeriodKey, Control: true, Alt: false, Shift: false)]));

      [XFOnUIThread] public void a_key_that_types_text_is_for_the_IDE_and_types_nothing()
      {
         PressAndRelease("+Ctrl +K -K -Ctrl +W");
         KeysGivenToTheIde.Must().Be("+Ctrl +K -K -Ctrl +W");
      }

      [XFOnUIThread] public void a_key_that_the_editor_uses_is_for_the_IDE()
      {
         PressAndRelease("+Ctrl +K -K +B -B -Ctrl");
         KeysGivenToTheIde.Must().Be("+Ctrl +K -K +B -B -Ctrl");
         Editor.Document.Text.Must().Be("one two");
      }

      [XFOnUIThread] public void a_first_stroke_said_by_the_character_that_its_key_types_counts_too()
      {
         PressAndRelease("+Ctrl +Period -Period -Ctrl +W");
         KeysGivenToTheIde.Must().Be("+Ctrl +OemPeriod -OemPeriod -Ctrl +W");
      }

      [XFOnUIThread] public void a_key_that_types_text_types_it_again_once_the_IDE_no_longer_waits()
      {
         PressAndRelease("+Ctrl +K -K -Ctrl +W -W");
         Tell(new MessageFromIde.AwaitSecondStroke(false));
         PressAndRelease("+X -X");
         KeysGivenToTheIde.Must().Be("+Ctrl +K -K -Ctrl +W -W");
      }

      [XFOnUIThread] public void after_another_shortcut_a_key_that_types_text_types_it()
      {
         PressAndRelease("+Ctrl +S -S -Ctrl +W -W");
         KeysGivenToTheIde.Must().Be("+Ctrl +S -S -Ctrl");
      }
   }
}
