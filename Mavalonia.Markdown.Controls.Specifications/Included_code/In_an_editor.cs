using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code;

public class In_an_editor
{
   const string Line = ACodeFile.InclusionOfTheRegion;

   static EditorInAWindow EditorOf(string markdown, CodeFilesInMemory? files = null)
   {
      var editor = new EditorInAWindow(markdown, codeFiles: files ?? ACodeFile.InMemory);
      editor.Window.RenderFrame();
      return editor;
   }

   static string Press(PhysicalKey key, string markdown) => EditorOf(markdown).Press(key).Markdown;

   ///<summary>How far below the top of <paramref name="markdown"/> the text <c>after</c> is.</summary>
   static double HeightUpToWhatIsAfter(string markdown, EditorInAWindow editor) => editor.BoundsOf("after")[0].Top - editor.BoundsOf(markdown)[0].Top;

   [XFOnUIThread] public void without_code_files_the_line_is_a_paragraph_as_any_other() => new EditorInAWindow($"{Line}‸").Blocks.Must().SequenceEqual([$"paragraph \"{Line}\""]);

   [XFOnUIThread] public void a_line_in_a_long_document_stays_one_when_the_text_beside_it_is_edited() =>
      EditorOf($"a\n\nb\n\nc\n\nd\n\nbef‸ore\n\n{Line}\n\nafter\n\ne\n\nf\n\ng").Press(PhysicalKey.Enter).Press(PhysicalKey.Backspace).Blocks.Skip(4).Take(3).Must().SequenceEqual(["paragraph \"before\"", $"inclusion \"{Line}\"", "paragraph \"after\""]);

   public class with_a_line_between_paragraphs : In_an_editor
   {
      readonly CodeFilesInMemory _files = ACodeFile.InMemory;
      readonly EditorInAWindow _editor;

      public with_a_line_between_paragraphs() => _editor = EditorOf($"before‸\n\n{Line}\n\nafter", _files);

      [XFOnUIThread] public void the_line_is_shown_as_it_is_written() => _editor.Blocks.Must().SequenceEqual(["paragraph \"before\"", $"inclusion \"{Line}\"", "paragraph \"after\""]);

      [XFOnUIThread] public void the_code_is_drawn_below_the_line()
      {
         var heightWithTheCode = HeightUpToWhatIsAfter(Line, _editor);
         _editor.Editor.CodeFiles = null;
         _editor.Window.RenderFrame();
         heightWithTheCode.Must().BeGreaterThan(HeightUpToWhatIsAfter(Line, _editor) + 60);
      }

      [XFOnUIThread] public void showing_the_code_changes_nothing_of_the_document() => _editor.Markdown.Must().Be($"before‸\n\n{Line}\n\nafter");

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_line_leads_to_the_lines_of_the_code_in_the_file() => _editor.Click(Line, RawInputModifiers.Control).ClickedLinks.Must().SequenceEqual(["shop.cs#L4-L7"]);

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_code_leads_to_its_lines_in_the_file()
      {
         _editor.Window.Click(PointInTheCode, RawInputModifiers.Control);
         _editor.ClickedLinks.Must().SequenceEqual(["shop.cs#L4-L7"]);
      }

      [XFOnUIThread] public void a_click_alone_on_the_code_leads_nowhere()
      {
         _editor.Window.Click(PointInTheCode);
         _editor.ClickedLinks.Must().BeEmpty();
      }

      [XFOnUIThread] public void a_click_on_the_code_puts_the_caret_in_the_line()
      {
         _editor.Window.Click(PointInTheCode);
         _editor.Editor.Selection.Caret.Must().Satisfy(it => it >= _editor.RangeOf(Line).Start && it <= _editor.RangeOf(Line).End);
      }

      [XFOnUIThread] public void a_click_alone_on_a_link_of_the_application_over_a_part_of_the_line_follows_the_link() => _editor.Link("shop.cs").Click("shop.cs").ClickedLinks.Must().SequenceEqual(["to: shop.cs"]);
      [XFOnUIThread] public void a_click_with_Ctrl_there_leads_to_the_lines_of_the_code() => _editor.Link("shop.cs").Click("shop.cs", RawInputModifiers.Control).ClickedLinks.Must().SequenceEqual(["shop.cs#L4-L7"]);

      [XFOnUIThread] public void a_click_with_Ctrl_on_the_line_in_the_source_leads_to_the_lines_of_the_code_too()
      {
         _editor.Editor.ShowsSource = true;
         _editor.Click(Line, RawInputModifiers.Control).ClickedLinks.Must().SequenceEqual(["shop.cs#L4-L7"]);
      }

      [XFOnUIThread] public void a_click_alone_on_the_line_in_the_source_leads_nowhere()
      {
         _editor.Editor.ShowsSource = true;
         _editor.Click(Line).ClickedLinks.Must().BeEmpty();
      }

      [XFOnUIThread] public void the_caret_goes_from_the_line_to_the_text_after_the_code_with_the_arrow_down()
      {
         _editor.Click(Line).Press(PhysicalKey.ArrowDown);
         _editor.Editor.Selection.Caret.Must().BeGreaterThan(_editor.RangeOf(Line).End);
      }

      [XFOnUIThread] public void the_code_is_drawn_as_the_file_has_become()
      {
         var before = HeightUpToWhatIsAfter(Line, _editor);
         _files[ACodeFile.Path] = "#region order\none line\n#endregion";
         _editor.Window.RenderFrame();
         HeightUpToWhatIsAfter(Line, _editor).Must().BeLessThan(before - 30);
      }

      [XFOnUIThread] public void a_click_with_Ctrl_leads_to_the_file_once_the_region_is_gone()
      {
         _files[ACodeFile.Path] = "";
         _editor.Window.RenderFrame();
         _editor.Click(Line, RawInputModifiers.Control).ClickedLinks.Must().SequenceEqual(["shop.cs"]);
      }

      [XFOnUIThread] public void an_editor_that_is_no_longer_in_a_window_does_not_follow_the_files_which_would_keep_it_alive()
      {
         _editor.Window.Content = new MarkdownView();
         _files.AreFollowed.Must().BeFalse();
      }

      ///<summary>In the box below the line.</summary>
      Point PointInTheCode => new(_editor.BoundsOf(Line)[0].Left + 20, _editor.BoundsOf(Line)[0].Bottom + 30);
   }

   public class editing_the_line : In_an_editor
   {
      static readonly string WithoutItsLastBracket = Line[..^1];

      [XFOnUIThread] public void can_be_typed_from_the_start() => EditorOf("‸").Type(Line).Blocks.Must().SequenceEqual([$"inclusion \"{Line}\""]);
      [XFOnUIThread] public void typed_from_the_start_is_written_as_it_is() => EditorOf("‸").Type(Line).Markdown.Must().Be($"{Line}‸");
      [XFOnUIThread] public void is_completed_by_its_last_bracket() => EditorOf($"{WithoutItsLastBracket}‸").Type("]").Markdown.Must().Be($"{Line}‸");
      [XFOnUIThread] public void becomes_text_without_its_last_bracket() => EditorOf($"{Line}‸").Press(PhysicalKey.Backspace).Blocks.Must().SequenceEqual([$"paragraph \"{WithoutItsLastBracket}\""]);
      [XFOnUIThread] public void becomes_text_as_it_is_written() => Press(PhysicalKey.Backspace, $"{Line}‸").Must().Be($"{WithoutItsLastBracket}‸");
      [XFOnUIThread] public void becomes_text_when_text_is_typed_after_it() => EditorOf($"{Line}‸").Type(" x").Markdown.Must().Be($"{Line} x‸");
      [XFOnUIThread] public void typing_in_its_path_writes_it_as_it_is() => EditorOf("[!code-csharp[](a‸.cs#order)]").Type("_b_").Markdown.Must().Be("[!code-csharp[](a_b_‸.cs#order)]");
      [XFOnUIThread] public void deleting_in_its_path_changes_nothing_else() => Press(PhysicalKey.Backspace, "[!code-csharp[](a_b_‸.cs#order)]").Must().Be("[!code-csharp[](a_b‸.cs#order)]");
      [XFOnUIThread] public void Enter_after_it_starts_a_paragraph_below_the_code() => Press(PhysicalKey.Enter, $"{Line}‸\n\nb").Must().Be($"{Line}\n\n‸\n\nb");
      [XFOnUIThread] public void Enter_after_it_at_the_end_starts_a_paragraph() => Press(PhysicalKey.Enter, $"{Line}‸").Must().Be($"{Line}\n\n‸");
      [XFOnUIThread] public void text_typed_after_Enter_is_a_paragraph() => EditorOf($"{Line}‸").Press(PhysicalKey.Enter).Type("b").Blocks.Must().SequenceEqual([$"inclusion \"{Line}\"", "paragraph \"b\""]);
      [XFOnUIThread] public void Backspace_at_the_start_of_the_text_after_it_goes_to_its_end() => Press(PhysicalKey.Backspace, $"{Line}\n\n‸b").Must().Be($"{Line}‸\n\nb");
      [XFOnUIThread] public void Backspace_in_the_empty_paragraph_after_it_removes_that() => Press(PhysicalKey.Backspace, $"{Line}\n\n‸").Must().Be($"{Line}‸");
      [XFOnUIThread] public void Backspace_at_its_start_goes_to_the_end_of_the_text_before_it() => Press(PhysicalKey.Backspace, $"a\n\n‸{Line}").Must().Be($"a‸\n\n{Line}");
      [XFOnUIThread] public void Delete_with_all_of_it_selected_leaves_an_empty_paragraph() => Press(PhysicalKey.Delete, $"a\n\n⟦{Line}⟧\n\nb").Must().Be("a\n\n‸\n\nb");

      [XFOnUIThread] public void a_change_of_the_files_has_only_the_file_read_anew_that_the_line_has_now()
      {
         var files = ACodeFile.InMemory;
         var editor = EditorOf("[!code-csharp[](s‸.cs#order)]", files);
         foreach(var typed in "hop")
         {
            editor.Type(typed.ToString());
            editor.Window.RenderFrame();
         }

         files.AskedFor.Clear();
         files[ACodeFile.Path] = "";
         editor.Window.RenderFrame();
         files.AskedFor.Must().SequenceEqual([ACodeFile.Path]);
      }

      [XFOnUIThread] public async Task is_pasted_as_it_is()
      {
         var editor = EditorOf("a\n\n‸");
         await editor.Window.PutOnTheClipboard(Line);
         editor.Press(PhysicalKey.V, RawInputModifiers.Control);
         await Task.Yield();
         editor.Markdown.Must().Be($"a\n\n{Line}‸");
      }
   }

   [XFOnUIThread] public void it_is_seen()
   {
      var editor = EditorOf($"The text before it.‸\n\n{Line}\n\n- An item\n\n  {Line}\n\n> A quote\n>\n> {Line}\n\n[!code-csharp[](shop.cs#payment)]\n\nThe text after it.");
      editor.Editor.Background = Brushes.White;
      editor.Window.RenderFrame().SaveForInspectionAs("Included code in an editor");
   }
}
