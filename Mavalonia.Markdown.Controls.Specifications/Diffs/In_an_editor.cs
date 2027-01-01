using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

public abstract class In_an_editor
{
   const string Diff = "```diff\n-one\n+two\n```";

   public class after_which_the_caret_is : In_an_editor
   {
      readonly DiffInAnEditor _editor = new($"before\n\n{Diff}\n\n‸after");

      SidesOfADifference Sides => _editor.Sides;

      [XFOnUIThread] public void it_is_shown_side_by_side() => (Sides.LinesBefore.Single(), Sides.LinesAfter.Single()).Must().Be(("- one", "+ two"));

      [XFOnUIThread] public void backspace_selects_it_and_deletes_it_when_pressed_again()
      {
         _editor.Press(PhysicalKey.ArrowLeft).Press(PhysicalKey.Backspace);
         _editor.Markdown.Must().Be("before\n\n```diff\n⟦-one\n+two⟧\n```\n\nafter");
         _editor.Press(PhysicalKey.Backspace);
         _editor.Markdown.Must().Be("before\n\n‸\n\nafter");
      }

      [XFOnUIThread] public void it_looks_otherwise_while_it_is_selected()
      {
         var before = _editor.Window.RenderFrame();
         _editor.Press(PhysicalKey.ArrowLeft).Press(PhysicalKey.Backspace);
         var selected = _editor.Window.RenderFrame();
         new { Before = IsOtherwise(Sides.Before, "one"), After = IsOtherwise(Sides.After, "two") }.Must().Be(new { Before = true, After = true });

         bool IsOtherwise(MarkdownView side, string text) => selected.DiffersInMostOf(PixelRect.FromRect(Sides.InTheWindow(side, text), scale: 1), before);
      }

      [XFOnUIThread] public void what_is_typed_beside_it_goes_in_a_paragraph_of_its_own() => _editor.Press(PhysicalKey.ArrowLeft).Type("x").Markdown.Must().Be($"before\n\n{Diff}\n\nx‸\n\nafter");

      [XFOnUIThread] public void what_the_find_bar_finds_in_it_is_highlighted_on_its_side()
      {
         _editor.Editor.Highlights = [new SourceHighlight(_editor.RangeOf("wo"), Brushes.Orange)];
         (Sides.LinesBefore.Single(), Sides.LinesAfter.Single()).Must().Be(("- one", "+ t[wo]"));
      }

      public class with_a_link_of_the_application_over_its_code : after_which_the_caret_is
      {
         public with_a_link_of_the_application_over_its_code()
         {
            _editor.Link("two");
            _editor.Window.RenderFrame();
         }

         [XFOnUIThread] public void a_click_on_it_with_Ctrl_follows_it()
         {
            _editor.Window.Click(Sides.InTheWindow(Sides.After, "two").Center, RawInputModifiers.Control);
            _editor.LinkClicks.Select(it => (it.Target, it.KeyModifiers)).Must().SequenceEqual([("to: two", KeyModifiers.Control)]);
         }

         [XFOnUIThread] public void the_pointer_looks_as_over_a_link_with_Ctrl_alone()
         {
            (CursorWith(RawInputModifiers.None), CursorWith(RawInputModifiers.Control)).Must().Be(("Ibeam", "Hand"));

            string CursorWith(RawInputModifiers modifiers)
            {
               _editor.Window.MoveThePointerTo(Sides.InTheWindow(Sides.After, "two").Center, modifiers);
               return Sides.After.Cursor!.ToString();
            }
         }
      }

      public class and_the_person_clicks_in_a_side : after_which_the_caret_is
      {
         public and_the_person_clicks_in_a_side() => _editor.Window.Click(Sides.InTheWindow(Sides.After, "two").Center);

         [XFOnUIThread] public void the_caret_of_the_text_stays_where_it_was() => _editor.Markdown.Must().Be($"before\n\n{Diff}\n\n‸after");

         [XFOnUIThread] public void keys_change_nothing()
         {
            _editor.Type("x").Press(PhysicalKey.Backspace).Press(PhysicalKey.Enter).Press(PhysicalKey.Delete);
            _editor.Markdown.Must().Be($"before\n\n{Diff}\n\n‸after");
         }

         [XFOnUIThread] public void and_then_in_the_text_the_person_writes_there()
         {
            _editor.Click("after").Press(PhysicalKey.End).Type("x");
            _editor.Markdown.Must().Be($"before\n\n{Diff}\n\nafterx‸");
         }
      }

      public class once_its_switch_says_unified : after_which_the_caret_is
      {
         public once_its_switch_says_unified() => _editor.Switch(Sides, "Unified");

         [XFOnUIThread] public void it_is_edited_as_it_is_written()
         {
            _editor.AllSides.Count.Must().Be(0);
            _editor.Click("+two").Press(PhysicalKey.End).Type("!").Markdown.Must().Be("before\n\n```diff\n-one\n+two!‸\n```\n\nafter");
         }

         [XFOnUIThread] public void it_stays_so_as_the_text_before_it_is_edited()
         {
            _editor.Click("before").Press(PhysicalKey.Home).Type("x").Press(PhysicalKey.Enter);
            _editor.AllSides.Count.Must().Be(0);
         }

         [XFOnUIThread] public void it_stays_so_as_the_caret_leaves_it()
         {
            _editor.Click("+two").Type("x").Click("after");
            _editor.AllSides.Count.Must().Be(0);
         }

         [XFOnUIThread] public void it_stays_so_whatever_the_layout_of_the_others_becomes()
         {
            _editor.ShowDiffsAs(DiffLayout.Unified).AllSides.Count.Must().Be(0);
            _editor.ShowDiffsAs(DiffLayout.SideBySide).AllSides.Count.Must().Be(0);
         }

         public class and_then_side_by_side : once_its_switch_says_unified
         {
            public and_then_side_by_side()
            {
               _editor.Click("+two").Press(PhysicalKey.End).Type("!");
               _editor.SwitchWhereItIsWritten("+two", "Side by side");
            }

            [XFOnUIThread] public void it_stays_so_when_the_others_become_unified() => _editor.ShowDiffsAs(DiffLayout.Unified).Sides.LinesAfter.Single().Must().Be("+ two!");

            [XFOnUIThread] public void it_is_shown_so_as_it_is_written_now() => Sides.LinesAfter.Single().Must().Be("+ two!");
            [XFOnUIThread] public void what_is_typed_then_is_not_in_it() => _editor.Type("x").Markdown.Must().Satisfy(it => it.Contains("```diff\n-one\n+two!\n```", StringComparison.Ordinal));
         }
      }
   }

   public class where_there_are_two : In_an_editor
   {
      [XFOnUIThread] public void a_switch_changes_the_one_that_it_is_at()
      {
         var editor = new DiffInAnEditor($"{Diff}\n\n```diff\n-three\n+four\n```\n\n‸");
         editor.Switch(editor.AllSides[0], "Unified").Sides.LinesAfter.Single().Must().Be("+ four");
         editor.Editor.DiffLayout.Must().Be(DiffLayout.SideBySide);
      }
   }

   public class that_shows_diffs_as_they_are_written : In_an_editor
   {
      readonly DiffInAnEditor _editor = new($"before\n\n{Diff}\n\n‸after");

      public that_shows_diffs_as_they_are_written() => _editor.ShowDiffsAs(DiffLayout.Unified);

      [XFOnUIThread] public void it_is_shown_so() => _editor.AllSides.Count.Must().Be(0);
      [XFOnUIThread] public void its_switch_shows_it_side_by_side() => _editor.SwitchWhereItIsWritten("+two", "Side by side").Sides.LinesAfter.Single().Must().Be("+ two");

      [XFOnUIThread] public void one_that_is_switched_stays_side_by_side_whatever_the_others_become()
      {
         _editor.SwitchWhereItIsWritten("+two", "Side by side");
         _editor.ShowDiffsAs(DiffLayout.SideBySide).AllSides.Count.Must().Be(1);
         _editor.ShowDiffsAs(DiffLayout.Unified).AllSides.Count.Must().Be(1);
      }
   }

   public class where_the_person_writes_one : In_an_editor
   {
      readonly DiffInAnEditor _editor = new("before\n\n‸");

      public where_the_person_writes_one()
      {
         _editor.Type("```");
         _editor.Type("diff").Press(PhysicalKey.Enter); // In the box that asks for the language.
         _editor.Type("-one").Press(PhysicalKey.Enter);
         _editor.Type("+two");
      }

      [XFOnUIThread] public void it_is_shown_as_it_is_written()
      {
         _editor.Markdown.Must().Be("before\n\n```diff\n-one\n+two‸\n```");
         _editor.AllSides.Count.Must().Be(0);
      }

      [XFOnUIThread] public void it_is_shown_side_by_side_once_the_caret_leaves_it()
      {
         _editor.Press(PhysicalKey.ArrowUp, times: 5);
         _editor.Window.RenderFrame();
         _editor.Sides.LinesAfter.Single().Must().Be("+ two");
      }

      [XFOnUIThread] public void its_switch_shows_it_side_by_side_at_once() => _editor.SwitchWhereItIsWritten("+two", "Side by side").Sides.LinesAfter.Single().Must().Be("+ two");
   }

   public class whose_source_is_shown_and_then_not : In_an_editor
   {
      [XFOnUIThread] public void it_is_side_by_side_again()
      {
         var editor = new DiffInAnEditor($"before\n\n{Diff}‸") { Editor = { ShowsSource = true } };
         editor.Window.RenderFrame();
         editor.Editor.ShowsSource = false;
         editor.Window.RenderFrame();
         editor.Sides.LinesAfter.Single().Must().Be("+ two");
      }
   }
}
