using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Editing;

///<summary>It's written as a hard line break, with a backslash, as viewers that follow CommonMark show a bare one as a space.</summary>
public class A_line_break_that_a_person_made
{
   static readonly Action<RenderedEditor> BreakTheLine = it => it.BreakLine();
   static readonly Action<RenderedEditor> DeleteBackwards = it => it.DeleteCharacterBefore();

   static string TypingOnTwoLines(string first, string second) => Of("‸", Type(first), BreakTheLine, Type(second));

   [XF] public void at_the_end_of_a_paragraph_has_no_backslash_as_it_would_be_shown() => Of("a‸", BreakTheLine).Must().Be("a\n‸");
   [XF] public void has_one_once_something_is_typed_after_it() => TypingOnTwoLines("a", "b").Must().Be("a\\\nb‸");
   [XF] public void has_one_once_something_is_pasted_after_it() => Of("a‸", BreakTheLine, it => it.Paste("b")).Must().Be("a\\\nb‸");
   [XF] public void has_one_in_a_quote() => Of("> a‸", BreakTheLine, Type("b")).Must().Be("> a\\\n> b‸");
   [XF] public void has_one_in_a_list_item() => Of("- a‸", BreakTheLine, Type("b")).Must().Be("- a\\\n  b‸");
   [XF] public void has_one_before_a_windows_line_break() => Of("x\r\n\r\na‸", BreakTheLine, Type("b")).Must().Be("x\r\n\r\na\\\r\nb‸");
   [XF] public void has_one_on_each_of_several_lines() => Of("a‸", BreakTheLine, Type("b"), BreakTheLine, Type("c")).Must().Be("a\\\nb\\\nc‸");
   [XF] public void has_one_after_a_backslash_that_is_shown() => TypingOnTwoLines("a\\", "b").Must().Be("a\\\\\\\nb‸");
   [XF] public void is_a_line_break_in_a_viewer_that_follows_CommonMark() => Markdig.Markdown.ToHtml(TypingOnTwoLines("a", "b").Replace("‸", "", StringComparison.Ordinal)).Must().Be("<p>a<br />\nb</p>\n");

   [XF] public void loses_its_backslash_when_all_after_it_is_deleted() => Of("a\\\nb‸", DeleteBackwards).Must().Be("a\n‸");
   [XF] public void gets_its_backslash_back_when_something_is_typed_there_again() => Of("a\\\nb‸", DeleteBackwards, Type("c")).Must().Be("a\\\nc‸");
   [XF] public void loses_its_backslash_when_a_new_block_is_started_there() => Of("a\\\n‸b", it => it.StartNewBlock()).Must().Be("a\n\n‸b");
   [XF] public void loses_its_backslash_when_code_that_starts_before_it_ends_after_it() => Of("`a\\\nb‸", Type("`")).Must().Be("`a\nb`‸");

   public class with_the_text_typed_after_it_undone : A_line_break_that_a_person_made
   {
      static string Undoing(params Action<RenderedEditor>[] edits) => Of("a‸", [BreakTheLine, Type("bc"), it => it.Undo(), ..edits]);

      [XF] public void has_no_backslash_and_the_caret_after_it() => Undoing().Must().Be("a\n‸");
      [XF] public void has_one_again_when_something_else_is_typed() => Undoing(Type("d")).Must().Be("a\\\nd‸");
      [XF] public void has_one_again_when_the_text_is_redone_with_the_caret_after_that() => Undoing(it => it.Redo()).Must().Be("a\\\nbc‸");
   }

   ///<summary>Such as the placeholder of an image that is pasted. The application keeps where it is as the text is edited, and loses it when that text is replaced, even by the same.</summary>
   public class with_text_after_it_that_an_application_inserted
   {
      const string Inserted = "[Image #1]";

      readonly RenderedEditor _editor = EditorOf("a‸");
      readonly TextSegment _inserted = new() { StartOffset = 2, Length = Inserted.Length };
      readonly List<string> _textsToldOf = [];

      TextDocument Document => _editor.Document;

      public with_text_after_it_that_an_application_inserted()
      {
         _editor.BreakLine();
         Document.Insert(_editor.Selection.Caret, Inserted);
         var segments = new TextSegmentCollection<TextSegment> { _inserted };
         Document.Changed += (_, change) => segments.UpdateOffsets(change);
         Document.TextChanged += (_, _) => _textsToldOf.Add(Document.Text);
      }

      [XF] public void has_no_backslash() => Document.Text.Must().Be("a\n[Image #1]");

      public class and_text_typed_after_that : with_text_after_it_that_an_application_inserted
      {
         public and_text_typed_after_that() => _editor.Type("b");

         [XF] public void has_a_backslash() => Document.Text.Must().Be("a\\\n[Image #1]b");
         [XF] public void leaves_the_caret_after_the_typed_text() => _editor.Selection.Must().Be(TextSelection.CaretAt(Document.TextLength));
         [XF] public void leaves_the_inserted_text_in_place() => Document.GetText(_inserted).Must().Be(Inserted);
         [XF] public void is_told_of_together_with_the_typed_text() => _textsToldOf.Must().SequenceEqual(["a\\\n[Image #1]b"]);

         public class which_is_undone : and_text_typed_after_that
         {
            public which_is_undone() => _editor.Undo();

            [XF] public void loses_its_backslash() => Document.Text.Must().Be("a\n[Image #1]");
            [XF] public void puts_the_caret_where_the_text_was_typed() => _editor.Selection.Must().Be(TextSelection.CaretAt(Document.TextLength));
            [XF] public void keeps_the_inserted_text_in_place() => Document.GetText(_inserted).Must().Be(Inserted);

            public class and_redone : which_is_undone
            {
               public and_redone() => _editor.Redo();

               [XF] public void gets_its_backslash_back() => Document.Text.Must().Be("a\\\n[Image #1]b");
               [XF] public void puts_the_caret_after_the_typed_text() => _editor.Selection.Must().Be(TextSelection.CaretAt(Document.TextLength));
               [XF] public void has_the_inserted_text_in_place() => Document.GetText(_inserted).Must().Be(Inserted);
            }
         }
      }
   }

   public class before_what_is_typed_as_another_block
   {
      [XF] public void has_no_backslash_before_a_list_item() => TypingOnTwoLines("a", "- b").Must().Be("a\n- b‸");
      [XF] public void has_no_backslash_before_a_numbered_list_item() => TypingOnTwoLines("a", "1. b").Must().Be("a\n1. b‸");
      [XF] public void has_no_backslash_before_a_heading() => TypingOnTwoLines("a", "# b").Must().Be("a\n# b‸");
      [XF] public void has_no_backslash_before_a_quote() => TypingOnTwoLines("a", "> b").Must().Be("a\n> b‸");
      [XF] public void has_one_before_text_that_starts_with_a_dash() => TypingOnTwoLines("a", "-5").Must().Be("a\\\n-5‸");
      [XF] public void has_none_before_a_line_that_underlines_a_heading_where_it_is_read() => TypingOnTwoLines("a", "==").Must().Be("a\n==‸");
   }

   ///<summary>There, a backslash would be read as a part of what the line ends with.</summary>
   public class after_what_a_backslash_would_be_a_part_of
   {
      [XF] public void has_no_backslash_after_a_path() => TypingOnTwoLines(@"in C:\Dev", "b").Must().Be("in C:\\Dev\nb‸");
      [XF] public void has_no_backslash_after_a_path_that_ends_in_one() => TypingOnTwoLines(@"in C:\Dev\", "b").Must().Be("in C:\\Dev\\\nb‸");
      [XF] public void has_no_backslash_after_a_url() => TypingOnTwoLines("see https://example.org/a", "b").Must().Be("see https://example.org/a\nb‸");
      [XF] public void has_one_after_a_link() => Of("[a](https://example.org)‸", BreakTheLine, Type("b")).Must().Be("[a](https://example.org)\\\nb‸");
      [XF] public void has_one_after_a_url_in_code() => TypingOnTwoLines("`https://example.org`", "b").Must().Be("`https://example.org`\\\nb‸");
      [XF] public void has_no_backslash_after_the_first_line_of_an_alert() => Of("> [!NOTE]‸", BreakTheLine, Type("b")).Must().Be("> [!NOTE]\n> b‸");
      [XF] public void leaves_the_alert_one_where_it_is_read() => RenderedMarkdown.Of(Of("> [!NOTE]‸", BreakTheLine, Type("b")).Replace("‸", "", StringComparison.Ordinal), MarkdownDialect.ForReading).Blocks.Count.Must().Be(2);

      [XF] public void has_one_once_more_text_is_typed_after_the_path() => Of("a‸\\\nb", Type(@" C:\Dev\"), Type(" c")).Must().Be("a C:\\Dev\\ c‸\\\nb");
   }

   ///<summary>What is typed at the end of a line that a hard line break ends is shown as it's typed.</summary>
   public class with_text_typed_right_before_it
   {
      [XF] public void loses_its_backslash_after_a_path() => Of("in ‸\\\nb", Type(@"C:\Dev")).Must().Be("in C:\\Dev‸\nb");
      [XF] public void loses_its_backslash_after_a_path_that_ends_in_one() => Of("in ‸\\\nb", Type(@"C:\Dev\")).Must().Be("in C:\\Dev\\‸\nb");
      [XF] public void loses_its_backslash_after_a_path_that_is_pasted() => Of("in ‸\\\nb", it => it.Paste(@"C:\Dev\")).Must().Be("in C:\\Dev\\‸\nb");
      [XF] public void loses_its_backslash_after_a_url() => Of("see ‸\\\nb", Type("https://example.org/a")).Must().Be("see https://example.org/a‸\nb");
      [XF] public void keeps_its_own_after_a_backslash() => Of("a‸\\\nb", Type("\\")).Must().Be("a\\\\‸\\\nb");
      [XF] public void keeps_its_own_after_a_backslash_and_more_text() => Of("a‸\\\nb", Type("\\c")).Must().Be("a\\\\c‸\\\nb");

      [XF] public void escapes_what_is_typed_after_a_backslash_when_that_is_punctuation() => Of("a‸\\\nb", Type("\\"), Type("*")).Must().Be("a\\*‸\\\nb");
      [XF] public void escapes_what_is_typed_after_a_backslash_when_a_list_was_made_meanwhile() => Of("a‸\\\nb", Type("\\"), it => it.ToggleList(ListKind.Numbered), Type("*")).Must().Be("1. a\\*‸\\\n   b");

      ///<summary>Until the code is ended, the backslash is text, which is written escaped there. In code, nothing is.</summary>
      public class that_is_code_with_a_backslash
      {
         static string Typing(string code) => Of("a ‸\\\nb", Type(code));

         [XF] public void leaves_the_code_as_it_was_typed() => Typing("`c\\`").Must().Be("a `c\\`‸\\\nb");
         [XF] public void leaves_it_as_it_was_typed_with_more_text_after_the_backslash() => Typing("`c\\d`").Must().Be("a `c\\d`‸\\\nb");
         [XF] public void leaves_both_of_two_backslashes() => Typing("`c\\\\`").Must().Be("a `c\\\\`‸\\\nb");
         [XF] public void leaves_an_escape_as_it_was_typed() => Typing("`\\*`").Must().Be("a `\\*`‸\\\nb");
         [XF] public void leaves_it_as_it_was_typed_when_a_char_was_deleted_meanwhile() => Of("a ‸\\\nb", Type("`c\\x"), it => it.DeleteCharacterBefore(), Type("`")).Must().Be("a `c\\`‸\\\nb");
         [XF] public void leaves_it_as_it_was_typed_when_a_list_was_made_meanwhile() => Of("a ‸\\\nb", Type("`c\\"), it => it.ToggleList(ListKind.Numbered), Type("`")).Must().Be("1. a `c\\`‸\\\n   b");
         [XF] public void leaves_it_as_it_was_typed_before_an_escape() => Of("a ‸\\*b", Type("`c\\`")).Must().Be("a `c\\`‸*b");
         [XF] public void leaves_the_backslash_of_text_that_is_no_code_escaped() => Of("a ‸\\\nb", Type("c\\ `d`")).Must().Be("a c\\\\ `d`‸\\\nb");
         [XF] public void leaves_a_pipe_in_a_cell_escaped() => Of("| ‸ |\n|---|", Type("`a|b`")).Must().Be("| `a\\|b`‸ |\n|---|");
      }
   }
}
