using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>
/// Markdown shows no space at the end of a cell, nor before the two that make a line break, until there is text after it.<br/>
/// The caret is drawn after the spaces that a person types there all the same, so they see that each was typed.
///</summary>
public class The_caret_after_spaces_that_are_not_shown
{
   static readonly string[] CellsEndingInMarkup = ["**a‸**", "**a**‸", "`a`‸", "[a‸](u)"];
   static readonly string[] MoreAndMoreSpaces = ["", " ", "  ", "   "];

   const string TableUnder = " | b |\n|---|---|\n| wider | c |";

   [XFOnUIThread] public void at_the_end_of_a_cell_is_drawn_where_it_is_once_there_is_text_after_them() =>
      new { NotShown = AfterTyping(" ", $"| a‸{TableUnder}"), Shown = In($"| a ‸x{TableUnder}") }.Must().Satisfy(it => IsAtTheSamePlace(it.NotShown, it.Shown));

   [XFOnUIThread] public void at_the_end_of_a_cell_that_is_not_in_the_header_is_drawn_where_it_is_once_there_is_text_after_them() =>
      new { NotShown = AfterTyping(" ", "| wider | b |\n|---|---|\n| a‸ | c |"), Shown = In("| wider | b |\n|---|---|\n| a ‸x | c |") }.Must().Satisfy(it => IsAtTheSamePlace(it.NotShown, it.Shown));

   [XFOnUIThread] public void at_the_end_of_a_cell_after_bold_text_and_code_is_drawn_right_of_where_it_is_before_them() =>
      CellsEndingInMarkup.Select(it => $"| {it}{TableUnder}").Where(it => AfterTyping(" ", it).Left <= In(it).Right).Must().BeEmpty();

   [XFOnUIThread] public void at_the_start_of_an_empty_cell_is_drawn_at_its_start_where_the_text_after_them_will_be() =>
      new { NotShown = AfterTyping(" ", "| ‸ | b |\n|---|---|"), Shown = In("|  ‸x | b |\n|---|---|") }.Must().Satisfy(it => IsAtTheSamePlace(it.NotShown, it.Shown));

   [XFOnUIThread] public void before_the_two_spaces_of_a_line_break_is_drawn_where_it_is_once_there_is_text_after_them() =>
      new { NotShown = AfterTyping(" ", "a‸  \nb"), Shown = In("a ‸x  \nb") }.Must().Satisfy(it => IsAtTheSamePlace(it.NotShown, it.Shown));

   [XFOnUIThread] public void is_drawn_further_on_with_each_of_them() =>
      MoreAndMoreSpaces.Select(it => AfterTyping(it, $"| a‸{TableUnder}").Left).ToList().Must().Satisfy(it => it.Zip(it.Skip(1)).All(pair => pair.First < pair.Second));

   [XFOnUIThread] public void is_drawn_where_it_was_once_they_are_deleted() =>
      new { Before = In($"| a‸{TableUnder}"), After = CaretOf(new EditorInAWindow($"| a‸{TableUnder}").Type("  ").Press(PhysicalKey.Backspace, times: 2)) }.Must().Satisfy(it => it.After == it.Before);

   [XFOnUIThread] public void stays_inside_the_cell_however_many_they_are() =>
      new { Caret = AfterTyping(new string(' ', 60), "| a‸ | b |\n|---|---|"), TheNextCell = In("| a | ‸b |\n|---|---|") }.Must().Satisfy(it => it.Caret.Right < it.TheNextCell.Left - 5);

   [XFOnUIThread] public void stays_in_sight_in_the_last_cell_of_a_table_as_wide_as_the_view()
   {
      var editor = new EditorInAWindow($"| a | {string.Join(' ', Enumerable.Repeat("word", 200))}‸ |\n|---|---|").Type(new string(' ', 200));
      new { Caret = CaretOf(editor), editor.Editor.Bounds.Width }.Must().Satisfy(it => it.Caret.Left > it.Width - 20 && it.Caret.Right < it.Width);
   }

   static bool IsAtTheSamePlace(Rect one, Rect other) => Math.Abs(one.Left - other.Left) < 0.6 && Math.Abs(one.Top - other.Top) < 0.6;

   static Rect In(string markdown) => CaretOf(new EditorInAWindow(markdown));

   static Rect AfterTyping(string spaces, string markdown, [CallerMemberName] string specification = "") => CaretOf(new EditorInAWindow(markdown).Type(spaces), specification);

   ///<summary>Where the caret is drawn, as the application and an input method are told too. The frame is saved for inspection, named after <paramref name="specification"/>.</summary>
   static Rect CaretOf(EditorInAWindow editor, [CallerMemberName] string specification = "")
   {
      editor.Window.RenderFrame().SaveForInspectionAs($"The caret after spaces that are not shown, {specification}, {editor.Markdown.Length} chars");
      var caret = editor.Editor.CaretRectangle;
      new { Application = caret, InputMethod = editor.InputMethodClient.CursorRectangle }.Must().Satisfy(it => it.Application == it.InputMethod);
      return caret;
   }
}
