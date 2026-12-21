using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Links_in_the_editor;

///<summary><see cref="MarkdownEditor.Links"/> in the source view, where they're drawn as the rendered view draws them. AvaloniaEdit shows URLs as links there by itself.</summary>
public class Text_shown_as_a_link_in_the_source_view
{
   const string URL = "https://b.invalid/docs/plan.md";

   static EditorInAWindow Source(string markdown) => new(markdown) { Editor = { ShowsSource = true } };
   static string FrameOf(EditorInAWindow editor) => editor.Window.RenderFrame().Fingerprint;

   [XFOnUIThread] public void is_underlined()
   {
      var editor = Source("‸a **two** `x.cs` b").Link("two", "x.cs");
      editor.Window.RenderFrame().SaveForInspectionAs("Links in the source view of an editor");
      new { two = editor.UnderlineOf("two"), code = editor.UnderlineOf("x.cs") }.Must().Satisfy(it => it.two.IsSolid && it.code.IsSolid);
   }

   [XFOnUIThread] public void dotted_is_underlined_with_dots()
   {
      var editor = Source("‸a NewOrder.Save b");
      editor.Editor.Links = [editor.LinkOver("NewOrder.") with { Underline = LinkUnderline.Dotted }, editor.LinkOver("Save")];
      new { NewOrder = editor.UnderlineOf("NewOrder"), Save = editor.UnderlineOf("Save") }.Must().Satisfy(it => it.NewOrder.IsDotted && it.Save.IsSolid);
   }

   [XFOnUIThread] public void in_a_colour_of_its_own_looks_as_one_where_that_is_the_colour_of_links()
   {
      var editor = Source("‸a two b");
      editor.Editor.Links = [editor.LinkOver("two") with { Foreground = Brushes.Purple }];
      var inItsOwnColour = FrameOf(editor);
      editor.Link("two").RenderedView.LinkForeground = Brushes.Purple;
      FrameOf(editor).Must().Be(inItsOwnColour);
   }

   [XFOnUIThread] public void takes_no_more_room_than_the_text_does()
   {
      var editor = Source("‸a two b");
      var before = editor.BoundsOf("b")[0];
      editor.Link("two").BoundsOf("b")[0].Must().Be(before);
   }

   [XFOnUIThread] public void that_is_no_more_looks_as_before()
   {
      var editor = Source("‸a two b");
      var before = FrameOf(editor);
      var linked = FrameOf(editor.Link("two"));
      new { before, linked, after = FrameOf(editor.Link()) }.Must().Satisfy(it => it.after == it.before && it.linked != it.before);
   }

   [XFOnUIThread] public void beyond_the_text_looks_as_before()
   {
      var editor = Source("‸a two b");
      var before = FrameOf(editor);
      editor.Editor.Links = [new SourceLink(new(1000, 1005), "x"), new SourceLink(new(-10, -5), "y")];
      FrameOf(editor).Must().Be(before);
   }

   [XFOnUIThread] public void across_two_lines_is_underlined_on_both()
   {
      var editor = Source("‸one two\nthree four").Link("two\nthree");
      new { two = editor.UnderlineOf("two"), three = editor.UnderlineOf("three") }.Must().Satisfy(it => it.two.IsSolid && it.three.IsSolid);
   }

   [XFOnUIThread] public void across_two_lines_is_clicked_on_both() =>
      Source("‸one two\nthree four").Link("two\nthree").Click("two").Click("three").Click("four").ClickedLinks.Must().SequenceEqual(["to: two\nthree", "to: two\nthree"]);

   ///<summary>AvaloniaEdit shows no URLs in a line of more than 3000 chars, which a paragraph may be.</summary>
   static readonly string AVeryLongLine = $"‸a two b {string.Concat(Enumerable.Repeat("word ", 700))}";

   [XFOnUIThread] public void in_a_very_long_line_is_underlined() => Source(AVeryLongLine).Link("two").UnderlineOf("two").Must().Satisfy(it => it.IsSolid);
   [XFOnUIThread] public void in_a_very_long_line_is_clicked() => Source(AVeryLongLine).Link("two").Click("two").ClickedLinks.Must().SequenceEqual(["to: two"]);

   [XFOnUIThread] public void that_a_line_wraps_in_is_clicked_on_both_rows()
   {
      var path = $"docs/{string.Concat(Enumerable.Repeat("a long path ", 12))}plan.md";
      var editor = Source($"‸a {path} b").Link(path);
      foreach(var row in editor.BoundsOf(path)) editor.Window.Click(row.Center);
      editor.ClickedLinks.Must().Satisfy(it => it.Count >= 2 && it.All(target => target == $"to: {path}"));
   }

   [XFOnUIThread] public void tells_that_its_first_and_last_chars_are_clicked_and_not_those_beside_it()
   {
      var editor = Source("‸abcde").Link("bcd");
      foreach(var character in "abcde") editor.Click(character.ToString());
      editor.ClickedLinks.Must().SequenceEqual(["to: bcd", "to: bcd", "to: bcd"]);
   }

   [XFOnUIThread] public void with_Ctrl_tells_that_it_is_clicked_with_Ctrl() => Source("‸a two b").Link("two").Click("two", RawInputModifiers.Control).LinkClicks.Select(it => it.KeyModifiers).Must().SequenceEqual([KeyModifiers.Control]);
   [XFOnUIThread] public void has_the_caret_put_in_it_by_a_click() => Source("‸a two b").Link("two").Click("two").Editor.Selection.Caret.Must().Satisfy(it => it is >= 2 and <= 5);
   [XFOnUIThread] public void where_a_link_written_in_the_markdown_is_tells_that_that_is_clicked() => Source("‸a [two](x) b").Link("two").Click("two").ClickedLinks.Must().SequenceEqual(["x"]);
   [XFOnUIThread] public void where_another_overlaps_it_tells_that_the_last_is_clicked() => Source("‸a two b").Link("two", "tw").Click("tw").ClickedLinks.Must().SequenceEqual(["to: tw"]);

   [XFOnUIThread] public void over_part_of_a_URL_is_clicked_rather_than_the_URL() => Source($"‸a {URL} b").Link("docs/plan.md").Click("docs/plan.md").ClickedLinks.Must().SequenceEqual(["to: docs/plan.md"]);
   [XFOnUIThread] public void over_part_of_a_URL_leaves_the_rest_of_the_URL_to_be_clicked() => Source($"‸a {URL} b").Link("docs/plan.md").Click("https://b").ClickedLinks.Must().SequenceEqual([URL]);

   [XFOnUIThread] public void over_part_of_a_URL_looks_as_it_does_elsewhere()
   {
      var editor = Source($"‸a {URL} b");
      editor.Editor.Links = [editor.LinkOver("docs/plan") with { Underline = LinkUnderline.Dotted }];
      editor.UnderlineOf("docs").Must().Satisfy(it => it.IsDotted);
   }

   [XFOnUIThread] public void has_the_pointer_look_like_a_hand_with_Ctrl() => CursorOver("two", RawInputModifiers.Control).Must().Be("Hand");
   [XFOnUIThread] public void has_the_pointer_look_as_over_text_without_Ctrl() => CursorOver("two", RawInputModifiers.None).Must().Be("Ibeam");

   static string CursorOver(string linked, RawInputModifiers modifiers)
   {
      var editor = Source("‸a two b").Link(linked);
      editor.Window.MoveThePointerTo(editor.BoundsOf(linked)[0].Center, modifiers);
      return editor.TextViewOfTheSource.Cursor!.ToString();
   }

   [XFOnUIThread] public void leaves_what_is_typed_and_deleted_beside_it_and_in_it_as_it_is()
   {
      var editor = Source("a t‸wo b").Link("two").Type("x");
      _ = FrameOf(editor.Link("txwo"));
      editor.Press(PhysicalKey.Backspace).Press(PhysicalKey.ArrowRight, times: 3).Type("y").Markdown.Must().Be("a two y‸b");
   }

   [XFOnUIThread] public void set_in_the_rendered_view_looks_as_one_set_in_the_source_view()
   {
      var switched = new EditorInAWindow("‸a two b").Link("two");
      _ = FrameOf(switched);
      switched.Editor.ShowsSource = true;
      FrameOf(switched).Must().Be(FrameOf(Source("‸a two b").Link("two")));
   }

   ///<summary>The application gives the text a colour of its own here, so that only the colour of links is another in the dark theme: another colour of the text would have all of it drawn anew.</summary>
   [XFOnUIThread] public void looks_in_a_theme_switched_to_as_in_a_window_that_has_it_from_the_start()
   {
      var switched = InATheme(ThemeVariant.Light);
      var inTheLight = switched.Window.RenderFrame().Fingerprint;
      switched.Theme.RequestedThemeVariant = ThemeVariant.Dark;

      new { inTheLight, switchedTo = switched.Window.RenderFrame().Fingerprint, dark = InATheme(ThemeVariant.Dark).Window.RenderFrame().Fingerprint }
        .Must().Satisfy(it => it.switchedTo == it.dark && it.switchedTo != it.inTheLight);

      static (ThemeVariantScope Theme, HeadlessWindow Window) InATheme(ThemeVariant variant)
      {
         var editor = EditorOf("a two b");
         editor.Foreground = Brushes.Gray;
         var theme = new ThemeVariantScope { Child = editor, RequestedThemeVariant = variant };
         return (theme, new HeadlessWindow(theme));
      }
   }

   ///<summary>As when a person chooses another accent colour in the settings of Windows.</summary>
   [XFOnUIThread] public void is_in_the_accent_colour_that_the_theme_has_now()
   {
      var editor = EditorOf("a two b");
      var window = new HeadlessWindow(editor);
      _ = window.RenderFrame();
      editor.Resources["SystemAccentColor"] = Colors.Purple;
      var inTheAccentColour = window.RenderFrame().Fingerprint;
      editor.Links = [..editor.Links.Select(it => it with { Foreground = Brushes.Purple })];
      window.RenderFrame().Fingerprint.Must().Be(inTheAccentColour);
   }

   ///<summary>As an application may style the rendered view, which isn't laid out while the source is shown.</summary>
   [XFOnUIThread] public void is_in_the_colour_that_the_applications_styles_have_for_links_also_where_the_source_is_shown_from_the_start()
   {
      var (styled, coloured) = (EditorOf("a two b"), EditorOf("a two b"));
      styled.Styles.Add(new Style(it => it.OfType<RenderedEditorView>()) { Setters = { new Setter(RenderedMarkdownView.LinkForegroundProperty, Brushes.Purple) } });
      coloured.Links = [..coloured.Links.Select(it => it with { Foreground = Brushes.Purple })];
      new HeadlessWindow(styled).RenderFrame().Fingerprint.Must().Be(new HeadlessWindow(coloured).RenderFrame().Fingerprint);
   }

   ///<summary>An editor that shows the source from the start, with <c>two</c> linked in <paramref name="markdown"/>.</summary>
   static MarkdownEditor EditorOf(string markdown)
   {
      var start = markdown.IndexOf("two", StringComparison.Ordinal);
      return new MarkdownEditor { Document = new TextDocument(markdown), ShowsSource = true, Links = [new SourceLink(new(start, start + 3), "x")] };
   }
}
