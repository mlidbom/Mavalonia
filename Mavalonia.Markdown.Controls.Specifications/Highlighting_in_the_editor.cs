using Avalonia.Input;
using Avalonia.Media;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary><see cref="MarkdownEditor.Highlights"/>: such as what a search has found, in either view, while a person edits.</summary>
public class Highlighting_in_the_editor
{
   const string Markdown = "# one\n\na **two** b‸\n\n- three";
   readonly EditorInAWindow _editor;

   public Highlighting_in_the_editor() : this(Markdown) {}

   private protected Highlighting_in_the_editor(string markdown) => _editor = new EditorInAWindow(markdown);

   private protected void Highlight(params string[] markdown) => _editor.Editor.Highlights = [..markdown.Select(it => new SourceHighlight(_editor.RangeOf(it), Brushes.Yellow))];

   private protected string Frame => _editor.Window.RenderFrame().Fingerprint;

   ///<summary>A frame of the editor, as it's set up, with <paramref name="highlighted"/> highlighted, in <paramref name="brushes"/> one over the other.</summary>
   string FrameWith(string highlighted, params IBrush[] brushes)
   {
      _editor.Editor.Highlights = [..brushes.Select(it => new SourceHighlight(_editor.RangeOf(highlighted), it))];
      return Frame;
   }

   public class in_the_rendered_view : Highlighting_in_the_editor
   {
      [XFOnUIThread] public void some_markdown_shows_it_otherwise()
      {
         var before = Frame;
         Highlight("**two**");
         _editor.Window.RenderFrame().SaveForInspectionAs("A highlight in the rendered view of an editor");
         Frame.Must().NotBe(before);
      }

      [XFOnUIThread] public void nothing_any_more_shows_it_as_before()
      {
         var before = Frame;
         Highlight("two");
         _ = Frame;
         Highlight();
         Frame.Must().Be(before);
      }

      [XFOnUIThread] public void what_is_beyond_the_text_shows_it_as_before()
      {
         var before = Frame;
         _editor.Editor.Highlights = [new SourceHighlight(new(1000, 1005), Brushes.Yellow), new SourceHighlight(new(-10, -5), Brushes.Yellow)];
         Frame.Must().Be(before);
      }

      [XFOnUIThread] public void markup_alone_shows_it_as_before()
      {
         var before = Frame;
         Highlight("# ");
         Frame.Must().Be(before);
      }

      [XFOnUIThread] public void the_markup_of_text_and_the_text_show_it_as_the_text_alone_does() => FrameWith("**two**", Brushes.Yellow).Must().Be(FrameWith("two", Brushes.Yellow));
      [XFOnUIThread] public void the_same_markdown_twice_shows_the_last() => FrameWith("two", Brushes.Yellow, Brushes.Orange).Must().NotBe(FrameWith("two", Brushes.Orange, Brushes.Yellow));
   }

   public class in_the_source_view : Highlighting_in_the_editor
   {
      public in_the_source_view() => _editor.Editor.ShowsSource = true;

      [XFOnUIThread] public void some_markdown_shows_it_otherwise()
      {
         var before = Frame;
         Highlight("**two**");
         _editor.Window.RenderFrame().SaveForInspectionAs("A highlight in the source view of an editor");
         Frame.Must().NotBe(before);
      }

      [XFOnUIThread] public void nothing_any_more_shows_it_as_before()
      {
         var before = Frame;
         Highlight("two");
         _ = Frame;
         Highlight();
         Frame.Must().Be(before);
      }

      [XFOnUIThread] public void what_is_beyond_the_text_shows_it_as_before()
      {
         var before = Frame;
         _editor.Editor.Highlights = [new SourceHighlight(new(1000, 1005), Brushes.Yellow), new SourceHighlight(new(-10, -5), Brushes.Yellow)];
         Frame.Must().Be(before);
      }

      [XFOnUIThread] public void markup_shows_it_otherwise() => FrameWith("**two**", Brushes.Yellow).Must().NotBe(FrameWith("two", Brushes.Yellow));
      [XFOnUIThread] public void the_same_markdown_twice_shows_the_last() => FrameWith("two", Brushes.Yellow, Brushes.Orange).Must().NotBe(FrameWith("two", Brushes.Orange, Brushes.Yellow));
      [XFOnUIThread] public void switching_to_the_rendered_view_shows_it_there()
      {
         Highlight("two");
         _editor.Editor.ShowsSource = false;
         var switchedTo = Frame;
         Highlight();
         var without = Frame;
         Highlight("two");
         new { switchedTo, without, highlightedThere = Frame }.Must().Satisfy(it => it.switchedTo == it.highlightedThere && it.switchedTo != it.without);
      }
   }

   public class that_is_over_a_word : Highlighting_in_the_editor
   {
      public that_is_over_a_word() : this("one t‸wo three") {}

      that_is_over_a_word(string markdown) : base(markdown) => Highlight("two");

      [XFOnUIThread] public void stays_over_it_as_text_is_typed_before_it() => Typed("x", at: "‸one two three").Highlighted.Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void stays_over_it_as_text_is_typed_after_it() => Typed("x", at: "one two three‸").Highlighted.Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void stays_over_it_without_text_typed_at_its_start() => Typed("x", at: "one ‸two three").Highlighted.Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void stays_over_it_without_text_typed_at_its_end() => Typed("x", at: "one two‸ three").Highlighted.Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void is_over_text_typed_inside_it() => Typed("x", at: "one t‸wo three").Highlighted.Must().SequenceEqual(["txwo"]);
      [XFOnUIThread] public void is_over_what_is_left_of_it_as_some_of_it_is_deleted() => _editor.Press(PhysicalKey.Backspace).Highlighted.Must().SequenceEqual(["wo"]);
      [XFOnUIThread] public void stays_over_it_as_its_paragraph_is_made_an_item_of_a_list()
      {
         _editor.Editor.ToggleList(ListKind.Bulleted);
         _editor.Highlighted.Must().SequenceEqual(["two"]);
      }

      [XFOnUIThread] public void goes_away_as_all_of_it_is_deleted() => Selecting("one ⟦two⟧ three").Press(PhysicalKey.Delete).Highlighted.Must().BeEmpty();
      [XFOnUIThread] public void goes_away_as_all_of_it_is_typed_over() => Selecting("one ⟦two⟧ three").Type("x").Highlighted.Must().BeEmpty();
      ///<summary>Making text bold, in either view, writes it anew inside its markup: what was there is removed, and the highlight's text with it.</summary>
      [XFOnUIThread] public void goes_away_as_all_of_it_is_made_bold() => Selecting("one ⟦two⟧ three").Press(PhysicalKey.B, RawInputModifiers.Control).Highlighted.Must().BeEmpty();
      [XFOnUIThread] public void is_over_text_typed_inside_it_where_it_is_bold() => new that_is_over_a_word("one **t‸wo** three").Typed("x", at: "one **t‸wo** three").Highlighted.Must().SequenceEqual(["txwo"]);
      [XFOnUIThread] public void is_over_text_typed_inside_it_in_an_item_of_a_list() => new that_is_over_a_word("- one\n- t‸wo three").Typed("x", at: "- one\n- t‸wo three").Highlighted.Must().SequenceEqual(["txwo"]);
      [XFOnUIThread] public void is_over_text_typed_inside_it_in_a_cell_of_a_table() => new that_is_over_a_word("| a | t‸wo |\n|---|---|").Typed("x", at: "| a | t‸wo |\n|---|---|").Highlighted.Must().SequenceEqual(["txwo"]);
      [XFOnUIThread] public void is_over_text_typed_inside_it_in_code() => new that_is_over_a_word("```\none t‸wo\n```").Typed("x", at: "```\none t‸wo\n```").Highlighted.Must().SequenceEqual(["txwo"]);
      [XFOnUIThread] public void stays_over_it_as_text_is_typed_before_it_in_the_source_view() => InTheSourceView().Typed("x", at: "‸one two three").Highlighted.Must().SequenceEqual(["two"]);
      [XFOnUIThread] public void is_over_text_typed_inside_it_in_the_source_view() => InTheSourceView().Typed("x", at: "one t‸wo three").Highlighted.Must().SequenceEqual(["txwo"]);

      [XFOnUIThread] public void stays_over_it_as_text_is_typed_before_it_in_another_editor_of_the_document()
      {
         var other = new EditorInAWindow(_editor.Editor.Document) { Editor = { Selection = new(0, 0) } };
         other.Type("x");
         _editor.Highlighted.Must().SequenceEqual(["two"]);
      }

      [XFOnUIThread] public void leaves_the_others_where_they_are_as_it_goes_away()
      {
         Highlight("one", "two", "three");
         Selecting("one ⟦two⟧ three").Press(PhysicalKey.Delete).Highlighted.Must().SequenceEqual(["one", "three"]);
      }

      [XFOnUIThread] public void goes_away_as_the_editor_edits_another_document()
      {
         _editor.Editor.Document = new TextDocument("one two three");
         _editor.Highlighted.Must().BeEmpty();
      }

      [XFOnUIThread] public void is_drawn_where_it_is_after_text_is_typed_before_it()
      {
         Typed("xx", at: "‸one two three");
         var moved = Frame;
         Highlight();
         var without = Frame;
         Highlight("two");
         new { moved, without, highlightedThere = Frame }.Must().Satisfy(it => it.moved == it.highlightedThere && it.moved != it.without);
      }

      EditorInAWindow Typed(string text, string at)
      {
         _editor.Editor.Selection = MarkdownWithSelection.Parse(at).Selection;
         return _editor.Type(text);
      }

      EditorInAWindow Selecting(string markdown)
      {
         _editor.Editor.Selection = MarkdownWithSelection.Parse(markdown).Selection;
         return _editor;
      }

      that_is_over_a_word InTheSourceView()
      {
         _editor.Editor.ShowsSource = true;
         return this;
      }
   }
}
