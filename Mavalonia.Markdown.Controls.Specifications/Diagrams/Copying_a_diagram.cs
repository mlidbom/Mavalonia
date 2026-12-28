using Avalonia.Input;
using Avalonia.Input.Platform;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>A diagram that is all that is selected. It's one thing to a person, so it's to be a diagram where they paste it in an editor, and what describes it in any other program.</summary>
public abstract class Copying_a_diagram
{
   const RawInputModifiers Ctrl = RawInputModifiers.Control;
   const RawInputModifiers CtrlShift = RawInputModifiers.Control | RawInputModifiers.Shift;
   const string Code = "graph TD\nab";

   static readonly string Diagram = ADiagram.InMarkdown(Code);

   ///<summary>An editor of <paramref name="markdown"/>, once the one diagram in it is drawn.</summary>
   static EditorInAWindow Editor(string markdown)
   {
      var editor = new EditorInAWindow(markdown);
      editor.Window.RenderFramesUntil(() => editor.Blocks.Any(it => it.Contains($"diagram \"{Code}\"", StringComparison.Ordinal)));
      return editor;
   }

   ///<summary>As a person selects it, who has the caret after it.</summary>
   static EditorInAWindow EditorWithItSelected(string markdown) => Editor(markdown).Press(PhysicalKey.Backspace);

   static async Task<EditorInAWindow> Paste(EditorInAWindow editor, PhysicalKey key = PhysicalKey.V, RawInputModifiers modifiers = Ctrl)
   {
      editor.Press(key, modifiers);
      await Task.Yield();
      return editor;
   }

   ///<summary>What pasting into <paramref name="into"/> makes of it, once <paramref name="copied"/> is on the clipboard.</summary>
   static async Task<string> Pasted(IClipboard copied, string into, PhysicalKey key = PhysicalKey.V, RawInputModifiers modifiers = Ctrl)
   {
      var editor = new EditorInAWindow(into);
      await editor.Window.Clipboard.SetDataAsync(await copied.TryGetDataAsync());
      return (await Paste(editor, key, modifiers)).Markdown;
   }

   public class in_an_editor : Copying_a_diagram
   {
      static IClipboard CopiedFrom(string markdown, RawInputModifiers modifiers = Ctrl) => EditorWithItSelected(markdown).Press(PhysicalKey.C, modifiers).Window.Clipboard;

      [XFOnUIThread] public async Task copies_what_describes_it_as_the_text() => (await CopiedFrom($"a\n\n{ADiagram.InMarkdown($"{Code}‸")}").TryGetTextAsync()).Must().Be(Code);
      [XFOnUIThread] public async Task as_markdown_copies_all_of_its_block_as_the_text() => (await CopiedFrom($"a\n\n{ADiagram.InMarkdown($"{Code}‸")}", CtrlShift).TryGetTextAsync()).Must().Be(Diagram);
      [XFOnUIThread] public async Task and_pasting_it_in_another_pastes_a_diagram() => (await Pasted(CopiedFrom(ADiagram.InMarkdown($"{Code}‸")), into: "b‸")).Must().Be($"b\n\n{Diagram}‸");
      [XFOnUIThread] public async Task and_pasting_it_as_a_quote_pastes_a_diagram_in_a_quote() => (await Pasted(CopiedFrom(ADiagram.InMarkdown($"{Code}‸")), into: "‸", PhysicalKey.Q, CtrlShift)).Must().Be("> ```mermaid\n> graph TD\n> ab\n> ```\n\n‸");
      [XFOnUIThread] public async Task and_pasting_it_as_text_pastes_what_describes_it() => (await Pasted(CopiedFrom(ADiagram.InMarkdown($"{Code}‸")), into: "‸", modifiers: CtrlShift)).Must().Be($"{Code}‸");
      [XFOnUIThread] public async Task and_pasting_it_in_code_pastes_what_describes_it() => (await Pasted(CopiedFrom(ADiagram.InMarkdown($"{Code}‸")), into: "```\n‸\n```")).Must().Be($"```\n{Code}‸\n```");
      [XFOnUIThread] public async Task keeps_what_its_fence_says() => (await Pasted(CopiedFrom("~~~mermaid title=\"x\"\ngraph TD\nab‸\n~~~"), into: "‸")).Must().Be("```mermaid title=\"x\"\ngraph TD\nab\n```‸");
      [XFOnUIThread] public async Task keeps_none_of_the_spaces_that_its_fence_is_indented_by() => (await Pasted(CopiedFrom("  ```mermaid\n  graph TD\n  ab‸\n  ```"), into: "‸")).Must().Be($"{Diagram}‸");
   }

   public class in_a_view : Copying_a_diagram
   {
      static ViewInAWindow ViewWithItSelected(string markdown)
      {
         var view = new ViewInAWindow(markdown);
         view.Window.RenderFramesUntil(() => view.BoundsOf("graph").Height > 50);
         return view.Click("graph").Click("graph");
      }

      [XFOnUIThread] public async Task copies_what_describes_it_as_the_text() => (await ViewWithItSelected($"a\n\n{Diagram}").Press(PhysicalKey.C, Ctrl).Window.Clipboard.TryGetTextAsync()).Must().Be(Code);
      [XFOnUIThread] public async Task and_pasting_it_in_an_editor_pastes_a_diagram() => (await Pasted(ViewWithItSelected($"a\n\n{Diagram}").Press(PhysicalKey.C, Ctrl).Window.Clipboard, into: "b‸")).Must().Be($"b\n\n{Diagram}‸");
      [XFOnUIThread] public void of_a_quote_gives_the_markdown_of_it_without_the_quote() => ViewWithItSelected("> a\n>\n> ```mermaid\n> graph TD\n> ab\n> ```").View.SelectedMarkdown.Must().Be(Diagram);

      [XFOnUIThread] public void with_a_link_that_has_a_label_before_it_gives_all_of_its_block()
      {
         var view = ViewWithItSelected($"a\n\n{Diagram}");
         view.View.Links = [new TextLink(view.RangeOf("a"), "x") { Label = "a longer label" }];
         view.Window.RenderFrame();
         view.View.SelectedMarkdown.Must().Be(Diagram);
      }
   }

   public class and_deleting_it_with_Ctrl_and_X : Copying_a_diagram
   {
      static EditorInAWindow EditorWithItCut(string markdown) => EditorWithItSelected(markdown).Press(PhysicalKey.X, Ctrl);

      [XFOnUIThread] public async Task and_pasting_it_after_other_text_moves_it()
      {
         var editor = await Paste(EditorWithItCut($"a\n\n{ADiagram.InMarkdown($"{Code}‸")}\n\nb").Press(PhysicalKey.End, Ctrl));
         (editor.Markdown, string.Join('|', editor.Blocks)).Must().Be(($"a\n\n\n\nb\n\n{Diagram}‸", $"paragraph \"a\"|paragraph \"\"|paragraph \"b\"|diagram \"{Code}\""));
      }

      [XFOnUIThread] public async Task and_pasting_it_at_once_leaves_the_document_as_it_was() =>
         (await Paste(EditorWithItCut($"a\n\n{ADiagram.InMarkdown($"{Code}‸")}\n\nb"))).Markdown.Must().Be($"a\n\n{Diagram}‸\n\nb");

      [XFOnUIThread] public async Task out_of_a_list_and_pasting_it_after_that_moves_it_there() =>
         (await Paste(EditorWithItCut("- a\n\n  ```mermaid\n  graph TD\n  ab‸\n  ```\n\nb").Press(PhysicalKey.End, Ctrl))).Markdown.Must().Be($"- a\n\n  \n\nb\n\n{Diagram}‸");

      [XFOnUIThread] public async Task and_pasting_it_in_a_list_moves_it_into_the_item() =>
         (await Paste(EditorWithItCut($"{ADiagram.InMarkdown($"{Code}‸")}\n\n- a").Press(PhysicalKey.End, Ctrl))).Markdown.Must().Be("\n\n- a\n\n  ```mermaid\n  graph TD\n  ab\n  ```‸");

      [XFOnUIThread] public async Task and_typing_after_pasting_it_goes_on_after_it() =>
         (await Paste(EditorWithItCut($"a\n\n{ADiagram.InMarkdown($"{Code}‸")}"))).Type("x").Markdown.Must().Be($"a\n\n{Diagram}\n\nx‸");
   }
}
