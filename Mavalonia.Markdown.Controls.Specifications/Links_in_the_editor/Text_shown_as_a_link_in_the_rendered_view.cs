using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Links_in_the_editor;

///<summary><see cref="MarkdownEditor.Links"/> in the rendered view: text that the application shows as links where the markdown has none, such as the paths that it finds.</summary>
public class Text_shown_as_a_link_in_the_rendered_view
{
   static string FrameOf(EditorInAWindow editor) => editor.Window.RenderFrame().Fingerprint;

   [XFOnUIThread] public void looks_as_a_link_written_in_the_markdown_does() => FrameOf(new EditorInAWindow("‸a two b").Link("two")).Must().Be(FrameOf(new EditorInAWindow("‸a [two](x) b")));
   [XFOnUIThread] public void in_code_looks_as_a_link_written_in_the_markdown_does() => FrameOf(new EditorInAWindow("‸a `x.cs` b").Link("x.cs")).Must().Be(FrameOf(new EditorInAWindow("‸a [`x.cs`](x) b")));
   [XFOnUIThread] public void with_its_markup_looks_as_the_text_alone_does() => FrameOf(new EditorInAWindow("‸a **two** b").Link("**two**")).Must().Be(FrameOf(new EditorInAWindow("‸a **two** b").Link("two")));
   [XFOnUIThread] public void in_a_block_of_code_is_underlined() => new EditorInAWindow("‸a\n\n```\nb x.cs\n```").Link("x.cs").UnderlineOf("x.cs").Must().Satisfy(it => it.IsSolid);
   [XFOnUIThread] public void in_front_matter_is_underlined() => new EditorInAWindow("---\nsee: x.cs\n---\n\n‸a", readsFrontMatter: true).Link("x.cs").UnderlineOf("x.cs").Must().Satisfy(it => it.IsSolid);
   [XFOnUIThread] public void in_a_cell_of_a_table_is_underlined() => new EditorInAWindow("‸a\n\n| b | x.cs |\n|---|---|").Link("x.cs").UnderlineOf("x.cs").Must().Satisfy(it => it.IsSolid);

   [XFOnUIThread] public void dotted_is_underlined_with_dots()
   {
      var editor = new EditorInAWindow("‸a NewOrder b");
      editor.Editor.Links = [editor.LinkOver("NewOrder") with { Underline = LinkUnderline.Dotted }];
      editor.UnderlineOf("NewOrder").Must().Satisfy(it => it.IsDotted);
   }

   [XFOnUIThread] public void in_a_colour_of_its_own_looks_as_one_where_that_is_the_colour_of_links()
   {
      var editor = new EditorInAWindow("‸a two b");
      editor.Editor.Links = [editor.LinkOver("two") with { Foreground = Brushes.Purple }];
      var inItsOwnColour = FrameOf(editor);
      editor.Link("two").RenderedView.LinkForeground = Brushes.Purple;
      FrameOf(editor).Must().Be(inItsOwnColour);
   }

   [XFOnUIThread] public void that_is_no_more_looks_as_before()
   {
      var editor = new EditorInAWindow("‸a two b");
      var before = FrameOf(editor);
      _ = FrameOf(editor.Link("two"));
      FrameOf(editor.Link()).Must().Be(before);
   }

   [XFOnUIThread] public void none_as_a_binding_may_give_looks_as_before()
   {
      var editor = new EditorInAWindow("‸a two b");
      var before = FrameOf(editor);
      editor.Editor.Links = null!;
      FrameOf(editor).Must().Be(before);
   }

   [XFOnUIThread] public void beyond_the_text_looks_as_before()
   {
      var editor = new EditorInAWindow("‸a two b");
      var before = FrameOf(editor);
      editor.Editor.Links = [new SourceLink(new(1000, 1005), "x"), new SourceLink(new(-10, -5), "y")];
      FrameOf(editor).Must().Be(before);
   }

   [XFOnUIThread] public void tells_that_it_is_clicked() => new EditorInAWindow("‸a two b").Link("two").Click("two").ClickedLinks.Must().SequenceEqual(["to: two"]);
   [XFOnUIThread] public void tells_nothing_when_the_text_beside_it_is_clicked() => new EditorInAWindow("‸a two b").Link("two").Click("b").ClickedLinks.Must().BeEmpty();
   [XFOnUIThread] public void with_Ctrl_tells_that_it_is_clicked_with_Ctrl() => new EditorInAWindow("‸a two b").Link("two").Click("two", RawInputModifiers.Control).LinkClicks.Select(it => it.KeyModifiers).Must().SequenceEqual([KeyModifiers.Control]);
   [XFOnUIThread] public void has_the_caret_put_in_it_by_a_click() => new EditorInAWindow("‸a two b").Link("two").Click("two").Editor.Selection.Caret.Must().Satisfy(it => it is >= 2 and <= 5);
   [XFOnUIThread] public void where_a_link_written_in_the_markdown_is_tells_that_that_is_clicked() => new EditorInAWindow("‸a [two](x) b").Link("two").Click("two").ClickedLinks.Must().SequenceEqual(["x"]);
   [XFOnUIThread] public void where_another_overlaps_it_tells_that_the_last_is_clicked() => new EditorInAWindow("‸a two b").Link("two", "tw").Click("tw").ClickedLinks.Must().SequenceEqual(["to: tw"]);

   [XFOnUIThread] public void has_the_pointer_look_like_a_hand_with_Ctrl() => CursorOver("two", RawInputModifiers.Control).Must().Be("Hand");
   [XFOnUIThread] public void has_the_pointer_look_as_over_text_without_Ctrl() => CursorOver("two", RawInputModifiers.None).Must().Be("Ibeam");

   static string CursorOver(string linked, RawInputModifiers modifiers)
   {
      var editor = new EditorInAWindow("‸a two b").Link(linked);
      editor.Window.MoveThePointerTo(editor.BoundsOf(linked)[0].Center, modifiers);
      return editor.RenderedView.Cursor!.ToString();
   }
}
