using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Front_matter;

public class In_an_editor_that_reads_it
{
   static EditorInAWindow EditorOf(string markdown) => new(markdown, readsFrontMatter: true);
   static IReadOnlyList<string> BlocksOf(string markdown) => EditorOf(markdown + "‸").Blocks;
   static string Press(PhysicalKey key, string markdown) => EditorOf(markdown).Press(key).Markdown;

   [XFOnUIThread] public void front_matter_is_a_block_of_YAML_code_before_the_markdown() => BlocksOf(ASkill.Markdown).Must().SequenceEqual(["code yaml \"name: a\ndescription: b\"", "heading 1 \"c\"", "paragraph \"d\""]);
   [XFOnUIThread] public void front_matter_with_the_line_breaks_of_Windows_is_one_too() => BlocksOf("---\r\nname: a\r\n---\r\n\r\nd").Must().SequenceEqual(["code yaml \"name: a\"", "paragraph \"d\""]);
   [XFOnUIThread] public void front_matter_ended_by_three_dots_is_one_too() => BlocksOf("---\nname: a\n...\n\nd").Must().SequenceEqual(["code yaml \"name: a\"", "paragraph \"d\""]);
   [XFOnUIThread] public void front_matter_whose_last_line_is_empty_is_one_too() => BlocksOf("---\nname: a\n\n---\n\nd").Must().SequenceEqual(["code yaml \"name: a\n\"", "paragraph \"d\""]);
   [XFOnUIThread] public void there_is_no_front_matter_without_a_line_that_ends_it() => BlocksOf("---\nname: a").Must().SequenceEqual(["break \"\"", "paragraph \"name: a\""]);
   [XFOnUIThread] public void there_is_no_front_matter_after_other_text() => BlocksOf("d\n\n---\nname: a\n---").Must().SequenceEqual(["paragraph \"d\"", "break \"\"", "paragraph \"name: a\n---\""]);

   ///<summary>An edit is worked out in the blocks around it, and those start with a line across the page here, and have another after text.</summary>
   [XFOnUIThread] public void lines_across_the_page_far_below_it_are_none_when_text_between_them_is_edited() =>
      EditorOf($"{ASkill.Markdown}\n\ne\n\nf\n\n---\n\ng: h\n\ni‸j\n\n---\n\nk\n\nl\n\nm").Press(PhysicalKey.Enter).Blocks.Skip(4).Take(6).Must().SequenceEqual(["paragraph \"f\"", "break \"\"", "paragraph \"g: h\"", "paragraph \"i\"", "paragraph \"j\"", "break \"\""]);

   [XFOnUIThread] public void its_plain_text_is_that_of_the_markdown_rendered_in_its_effective_dialect()
   {
      var editor = EditorOf(ASkill.Markdown + "‸").Editor;
      editor.PlainText.Value.Must().Be(Rendering.RenderedMarkdown.Of(ASkill.Markdown, editor.EffectiveDialect).PlainText.Value);
   }

   [XFOnUIThread] public void its_effective_dialect_is_that_for_editing_with_front_matter_when_it_shows_no_diffs_side_by_side()
   {
      var editor = EditorOf(ASkill.Markdown + "‸").Editor;
      editor.DiffLayout = DiffLayout.Unified;
      editor.EffectiveDialect.Must().Be(Rendering.MarkdownDialect.ForEditing.WithFrontMatter);
   }

   [XFOnUIThread] public async Task front_matter_is_drawn_as_a_block_of_YAML_code_is()
   {
      await ViewInAWindow.WorkOutTheColoursOf("name: drawn in an editor", "yaml");
      var fenced = new EditorInAWindow("```yaml\nname: drawn in an editor‸\n```").Window.RenderFrame();
      EditorOf("---\nname: drawn in an editor‸\n---").Window.RenderFrame().Fingerprint.Must().Be(fenced.Fingerprint);
   }

   [XFOnUIThread] public void showing_front_matter_changes_nothing_of_the_document()
   {
      const string WithTheLineBreaksOfWindows = "---\r\nname: a  \r\n---  \r\n\r\n# c\r\n";
      var editor = EditorOf(WithTheLineBreaksOfWindows + "‸");
      editor.Window.RenderFrame();
      editor.Editor.Document.Text.Must().Be(WithTheLineBreaksOfWindows);
   }

   [XFOnUIThread] public void front_matter_is_typed_in_as_it_is_written() => EditorOf("---\nname: a‸\n---").Type("**b**").Markdown.Must().Be("---\nname: a**b**‸\n---");
   [XFOnUIThread] public void front_matter_that_is_completed_by_the_dash_that_its_first_line_lacks_leaves_the_caret_there() => EditorOf("--‸\nname: a\n---").Type("-").Markdown.Must().Be("---‸\nname: a\n---");
   [XFOnUIThread] public void front_matter_that_is_completed_by_the_dash_that_its_last_line_lacks_leaves_the_caret_there() => EditorOf("---\nname: a\n--‸").Type("-").Markdown.Must().Be("---\nname: a\n---‸");
   [XFOnUIThread] public void front_matter_can_be_typed_from_the_start() => EditorOf("‸").Type("---").Type("name: a").Press(PhysicalKey.Enter).Type("---").Blocks.Must().SequenceEqual(["code yaml \"\nname: a\n\""]);
   [XFOnUIThread] public void front_matter_gets_a_line_with_Enter() => Press(PhysicalKey.Enter, "---\nname: a‸\n---").Must().Be("---\nname: a\n‸\n---");
   [XFOnUIThread] public void front_matter_gets_a_line_with_the_line_break_of_Windows_where_the_document_has_those() => Press(PhysicalKey.Enter, "---\r\nname: a‸\r\n---\r\n\r\nd").Must().Be("---\r\nname: a\r\n‸\r\n---\r\n\r\nd");
   [XFOnUIThread] public void front_matter_is_left_with_Enter_on_its_empty_last_line() => Press(PhysicalKey.Enter, "---\nname: a\n‸\n---\n\nd").Must().Be("---\nname: a\n---\n\n‸\n\nd");
   [XFOnUIThread] public void front_matter_is_gone_into_with_Backspace_at_the_start_of_the_block_after_it() => Press(PhysicalKey.Backspace, "---\nname: a\n---\n\n‸d").Must().Be("---\nname: a‸\n---\n\nd");
   [XFOnUIThread] public void front_matter_stays_as_it_is_with_Backspace_at_its_start() => Press(PhysicalKey.Backspace, "---\n‸name: a\n---").Must().Be("---\n‸name: a\n---");
   [XFOnUIThread] public void front_matter_whose_only_line_is_empty_goes_away_with_Backspace() => Press(PhysicalKey.Backspace, "---\n‸\n---\n\nd").Must().Be("‸\n\nd");
   [XFOnUIThread] public void front_matter_loses_only_what_is_selected_of_it_when_what_is_selected_is_deleted() => Press(PhysicalKey.Delete, "---\nname: ⟦a\n---\n\nd⟧e").Must().Be("---\nname: ‸\n---\n\ne");

   [XFOnUIThread] public async Task front_matter_is_pasted_in_as_it_is_written()
   {
      var editor = EditorOf("---\nname: a‸\n---");
      await editor.Window.PutOnTheClipboard("**b**\n\nc");
      editor.Press(PhysicalKey.V, RawInputModifiers.Control);
      await Task.Yield();
      editor.Markdown.Must().Be("---\nname: a**b**\n\nc‸\n---");
   }

   [XFOnUIThread] public void front_matter_is_read_once_the_application_starts_reading_it_in_an_editor_that_is_shown() =>
      new EditorInAWindow(ASkill.Markdown + "‸") { Editor = { ReadsFrontMatter = true } }.Blocks.Must().SequenceEqual(BlocksOf(ASkill.Markdown));

   [XFOnUIThread] public void front_matter_is_a_line_across_the_page_again_once_the_application_stops_reading_it()
   {
      var editor = EditorOf(ASkill.Markdown + "‸");
      editor.Editor.ReadsFrontMatter = false;
      editor.Blocks.Must().SequenceEqual(ASkill.BlocksInAnEditorWithoutFrontMatter);
   }
}
