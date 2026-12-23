using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Xunit;
using static Mavalonia.Markdown.Specifications.Editing.Editing;

namespace Mavalonia.Markdown.Specifications.Rendering;

///<summary>What a person writes in the editor, where it is then only read, such as a message once it is sent: it looks as it did while it was written.</summary>
public abstract class Markdown_written_in_the_editor_and_rendered_for_reading
{
   static readonly Action<RenderedEditor> GoToTheCharacterBefore = it => it.Move(CaretMovement.ToTheCharacterBefore);
   static readonly Action<RenderedEditor> PressEnter = it => it.StartNewBlock();
   static readonly Action<RenderedEditor> PressShiftAndEnter = it => it.BreakLine();

   private protected IReadOnlyList<string> ShownInTheEditor { get; private set; } = [];
   private protected IReadOnlyList<string> ShownWhereItIsRead { get; private set; } = [];

   private protected void Write(params Action<RenderedEditor>[] edits)
   {
      using var editor = EditorOf("‸");
      foreach(var edit in edits) edit(editor);

      ShownInTheEditor = editor.Rendered.Described;
      ShownWhereItIsRead = RenderedMarkdown.Of(editor.Document.Text, MarkdownDialect.ForReading).Described;
   }

   public abstract class with_empty_paragraphs_between_blocks : Markdown_written_in_the_editor_and_rendered_for_reading
   {
      [Fact] public void shows_the_blocks_that_the_editor_shows() => ShownWhereItIsRead.Must().SequenceEqual(ShownInTheEditor);

      public class typed_between_paragraphs : with_empty_paragraphs_between_blocks
      {
         public typed_between_paragraphs() => Write(Type("First\nSecond\n\nThird"));

         [XF] public void shows_the_empty_paragraph_above_the_third() => ShownWhereItIsRead.Must().SequenceEqual(["paragraph \"First\"", "paragraph \"Second\"", "paragraph \"\"", "paragraph \"Third\""]);
      }

      public class typed_twice_between_paragraphs : with_empty_paragraphs_between_blocks
      {
         public typed_twice_between_paragraphs() => Write(Type("First\n\n\nSecond"));

         [XF] public void shows_both() => ShownWhereItIsRead.Must().SequenceEqual(["paragraph \"First\"", "paragraph \"\"", "paragraph \"\"", "paragraph \"Second\""]);
      }

      public class typed_between_paragraphs_of_a_quote : with_empty_paragraphs_between_blocks
      {
         public typed_between_paragraphs_of_a_quote() => Write(Type("> a\nb"), GoToTheCharacterBefore, PressEnter);

         [XF] public void shows_it_in_the_quote() => ShownWhereItIsRead.Must().SequenceEqual(["quote > paragraph \"a\"", "quote > paragraph \"\"", "quote > paragraph \"b\""]);
      }

      public class typed_between_two_lists : with_empty_paragraphs_between_blocks
      {
         public typed_between_two_lists() => Write(Type("- a\n\n\n- b"));

         [XF] public void shows_it_outside_them() => ShownWhereItIsRead.Must().SequenceEqual(["• > paragraph \"a\"", "paragraph \"\"", "• > paragraph \"b\""]);
      }
   }

   public abstract class with_empty_lines : Markdown_written_in_the_editor_and_rendered_for_reading
   {
      [Fact] public void shows_the_blocks_that_the_editor_shows() => ShownWhereItIsRead.Must().SequenceEqual(ShownInTheEditor);

      public class typed_inside_a_paragraph : with_empty_lines
      {
         public typed_inside_a_paragraph() => Write(Type("ab"), GoToTheCharacterBefore, PressShiftAndEnter, PressShiftAndEnter);

         [XF] public void shows_it() => ShownWhereItIsRead.Must().SequenceEqual(["paragraph \"a\n\nb\""]);
      }

      public class typed_at_the_end_of_a_paragraph_before_another : with_empty_lines
      {
         public typed_at_the_end_of_a_paragraph_before_another() => Write(Type("a\nb"), GoToTheCharacterBefore, GoToTheCharacterBefore, PressShiftAndEnter);

         [XF] public void shows_it() => ShownWhereItIsRead.Must().SequenceEqual(["paragraph \"a\n\"", "paragraph \"b\""]);
      }
   }

   public class with_empty_paragraphs_typed_before_and_after_all_else : Markdown_written_in_the_editor_and_rendered_for_reading
   {
      public with_empty_paragraphs_typed_before_and_after_all_else() => Write(Type("\n\na\n\n"));

      [XF] public void shows_none_of_them() => ShownWhereItIsRead.Must().SequenceEqual(["paragraph \"a\""]);

      ///<summary>The editor has them only to give a person somewhere to type.</summary>
      [XF] public void shows_fewer_blocks_than_the_editor_shows() => ShownWhereItIsRead.Count.Must().BeLessThan(ShownInTheEditor.Count);
   }
}
