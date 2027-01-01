using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams;
using Mavalonia.Markdown.Controls.Specifications.Front_matter;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Included_code;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

///<summary>Where a <see cref="MarkdownView"/> shows something else than the text of its markdown, or than a <see cref="MarkdownEditor"/> shows of it.</summary>
public static class Clicking_in_what_is_shown_as_something_else
{
   public class as_the_label_that_the_application_gives_a_link
   {
      static ViewToWriteIn WithALabel(string label)
      {
         var view = new ViewToWriteIn("a **bcd** e");
         view.View.Links = [new TextLink(view.RangeOf("bcd"), "x") { Label = label }];
         view.Window.RenderFrame();
         return view;
      }

      readonly ViewToWriteIn _view = WithALabel("some label");

      string AtAPartOfTheLabel(double part) => _view.At(_view.BoundsOf("bcd") is var bounds ? new Point(bounds.Left + part * bounds.Width, bounds.Center.Y) : default);

      [XFOnUIThread] public void near_its_start_is_before_the_text_that_it_is_over() => (AtAPartOfTheLabel(0), AtAPartOfTheLabel(0.4)).Must().Be(("a ‸**bcd** e", "a ‸**bcd** e"));
      [XFOnUIThread] public void near_its_end_is_after_the_text_that_it_is_over() => (AtAPartOfTheLabel(0.6), AtAPartOfTheLabel(1)).Must().Be(("a **bcd‸** e", "a **bcd‸** e"));
      [XFOnUIThread] public void after_it_is_where_it_is_in_the_markdown() => _view.AtTheEndOf("e").Must().Be("a **bcd** e‸");

      [XFOnUIThread] public void that_wraps_is_at_the_end_that_is_nearer_when_it_is_read()
      {
         var view = WithALabel(string.Join(' ', Enumerable.Repeat("label", 100)));
         var lines = view.View.BoundsOf(view.RangeOf("bcd"));
         (view.At(lines[0].TopRight), view.At(lines[^1].BottomLeft)).Must().Be(("a ‸**bcd** e", "a **bcd‸** e"));
      }
   }

   public class as_the_code_that_a_line_includes
   {
      const string Line = ACodeFile.InclusionOfTheRegion;

      readonly ViewToWriteIn _view = new($"before\n\n{Line}\n\nafter") { View = { CodeFiles = ACodeFile.InMemory } };

      public as_the_code_that_a_line_includes() => _view.Window.RenderFrame();

      Rect Code => _view.BoundsOf(Line) is var firstLine ? firstLine.WithHeight(_view.View.BoundsOf(_view.RangeOf(Line))[^1].Bottom - firstLine.Top) : default;

      [XFOnUIThread] public void on_its_first_line_is_before_the_line_that_includes_it() => _view.At(Code.TopLeft).Must().Be($"before\n\n‸{Line}\n\nafter");
      [XFOnUIThread] public void on_its_last_line_is_after_the_line_that_includes_it() => _view.At(Code.BottomLeft).Must().Be($"before\n\n{Line}‸\n\nafter");
      [XFOnUIThread] public void after_it_is_where_it_is_in_the_markdown() => _view.AtTheStartOf("after").Must().Be($"before\n\n{Line}\n\n‸after");
   }

   public class as_a_diagram
   {
      const string Before = $"before\n\n```mermaid\n‸{ADiagram.Description}\n```\n\nafter";
      const string After = $"before\n\n```mermaid\n{ADiagram.Description}‸\n```\n\nafter";

      static readonly string Markdown = Before.Replace("‸", "", StringComparison.Ordinal);

      readonly ViewToWriteIn _view = new(Markdown);

      public as_a_diagram() => _view.Window.RenderFramesUntil(() => _view.IsDrawnAsDiagram(ADiagram.Description));

      Point OnTheLeft => _view.BoundsOf(ADiagram.Description) is var bounds ? new Point(bounds.Left + bounds.Width * 0.4, bounds.Center.Y) : default;
      Point OnTheRight => _view.BoundsOf(ADiagram.Description) is var bounds ? new Point(bounds.Left + bounds.Width * 0.6, bounds.Center.Y) : default;

      static string ClickInAnEditor(Point point)
      {
         var editor = new EditorInAWindow($"‸{Markdown}");
         editor.Window.RenderFrame();
         editor.Window.RenderFramesUntilDiagramsAreDrawn();
         editor.Window.Click(editor.Window.PointOf(editor.RenderedView, point));
         return editor.Markdown;
      }

      [XFOnUIThread] public void on_its_left_half_is_at_the_start_of_its_code_as_in_an_editor() => (_view.At(OnTheLeft), ClickInAnEditor(OnTheLeft)).Must().Be((Before, Before));
      [XFOnUIThread] public void on_its_right_half_is_at_the_end_of_its_code_as_in_an_editor() => (_view.At(OnTheRight), ClickInAnEditor(OnTheRight)).Must().Be((After, After));
   }

   ///<summary>In an editor, a click on such a diff leaves the caret where it was.</summary>
   public class as_a_diff_side_by_side
   {
      readonly ViewToWriteIn _view = new("```diff\n-one\n+two\n```");

      Rect Diff => _view.BoundsOf("-one");

      [XFOnUIThread] public void on_its_left_half_is_at_the_start_of_its_code() => _view.At(new Point(Diff.Left + 20, Diff.Center.Y)).Must().Be("```diff\n‸-one\n+two\n```");
      [XFOnUIThread] public void on_its_right_half_is_at_the_end_of_its_code() => _view.At(new Point(_view.View.Bounds.Width - 30, Diff.Center.Y)).Must().Be("```diff\n-one\n+two‸\n```");
   }

   ///<summary>An editor shows its markup instead.</summary>
   public class as_the_description_of_an_image_that_is_not_loaded
   {
      readonly ViewToWriteIn _view = new("a ![b c d](e.png) f");

      [XFOnUIThread] public void near_its_start_is_before_its_markup() => _view.AtTheEndOf("b").Must().Be("a ‸![b c d](e.png) f");
      [XFOnUIThread] public void near_its_end_is_after_its_markup() => _view.AtTheStartOf("d").Must().Be("a ![b c d](e.png)‸ f");
   }

   ///<summary>A click on the box in an editor ticks it, and leaves the caret where it was.</summary>
   public class as_the_box_of_a_task
   {
      readonly ViewToWriteIn _view = new("- [ ] a\n- [x]  b\n- [ ] ");

      Point BoxBefore(string text) => _view.BoundsOf(text) is var bounds ? new Point(bounds.Left - 10, bounds.Center.Y) : default;

      [XFOnUIThread] public void is_at_the_start_of_the_text_after_it() => _view.At(BoxBefore("a")).Must().Be("- [ ] ‸a\n- [x]  b\n- [ ] ");
      [XFOnUIThread] public void is_after_all_the_spaces_after_it() => _view.At(BoxBefore("b")).Must().Be("- [ ] a\n- [x]  ‸b\n- [ ] ");
      [XFOnUIThread] public void without_text_is_where_its_text_goes() => _view.BelowTheText.Must().Be("- [ ] a\n- [x]  b\n- [ ] ‸");
   }

   public class as_front_matter
   {
      readonly ViewToWriteIn _view = new(ASkill.Markdown) { View = { ReadsFrontMatter = true } };

      [XFOnUIThread] public void is_there() => _view.AtTheEndOf("name").Must().Be("---\nname‸: a\ndescription: b\n---\n\n# c\n\nd");
   }

   ///<summary>The rendered view of an editor always reads markdown.</summary>
   public class as_plain_text
   {
      readonly ViewToWriteIn _view = new("a **b**\n\n- c ") { View = { Dialect = MarkdownDialect.PlainText } };

      [XFOnUIThread] public void is_there_also_in_what_would_be_markup() => _view.AtTheEndOf("*").Must().Be("a *‸*b**\n\n- c ");
      [XFOnUIThread] public void below_the_text_is_at_its_end() => _view.BelowTheText.Must().Be("a **b**\n\n- c ‸");
   }

   ///<summary>What only an editor shows.</summary>
   public class without_all_of_the_white_space
   {
      static string InAnEditor(string markdown, Func<Rect, Point> point)
      {
         var editor = new EditorInAWindow($"‸{markdown}");
         editor.Window.Click(point(new Rect(editor.Window.PointOf(editor.Editor, default), editor.Editor.Bounds.Size)) - new Vector(1, 1));
         return editor.Markdown;
      }

      [XFOnUIThread] public void to_the_right_of_a_text_that_ends_with_spaces_is_after_them_as_in_an_editor() =>
         (new ViewToWriteIn("a  ").RightOf("a"), InAnEditor("a  ", it => it.TopRight + new Vector(0, 20))).Must().Be(("a  ‸", "a  ‸"));

      [XFOnUIThread] public void to_the_right_of_the_last_line_of_any_block_is_after_the_spaces_that_it_ends_with() =>
         (new ViewToWriteIn("# a \n\nb").RightOf("a"), new ViewToWriteIn("- a\n- **b** \n- c").RightOf("b"), new ViewToWriteIn("> a \r\n\r\nb").RightOf("a")).Must().Be(("# a ‸\n\nb", "- a\n- **b** ‸\n- c", "> a ‸\r\n\r\nb"));

      [XFOnUIThread] public void below_a_text_that_ends_with_empty_lines_is_at_the_end_of_the_text_rather_than_on_the_last_of_them_as_in_an_editor() =>
         (new ViewToWriteIn("a\n\n").BelowTheText, InAnEditor("a\n\n", it => it.BottomRight)).Must().Be(("a‸\n\n", "a\n\n‸"));

      [XFOnUIThread] public void above_a_text_that_starts_with_empty_lines_is_in_the_text_rather_than_on_the_first_of_them_as_in_an_editor() =>
         (new ViewToWriteIn("\n\na").AboveTheText, InAnEditor("\n\na", it => it.TopRight + new Vector(0, 5))).Must().Be(("\n\na‸", "‸\n\na"));
   }

   public class without_a_comment
   {
      [XFOnUIThread] public void at_the_text_before_it_is_before_the_comment() => new ViewToWriteIn("ab <!-- c --> d").AtTheEndOf("b").Must().Be("ab‸ <!-- c --> d");
      [XFOnUIThread] public void at_the_text_after_it_is_after_the_comment() => new ViewToWriteIn("ab <!-- c --> d").AtTheEndOf("d").Must().Be("ab <!-- c --> d‸");
   }
}
