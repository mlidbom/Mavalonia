using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

///<summary>As it does unless a person is writing the code: the diagram is in place of it.</summary>
public class In_an_editor_that_hides_the_code
{
   static readonly string Markdown = $"before\n\n{ADiagram.Markdown}\n\nafter";

   ///<summary>An editor of <paramref name="markdown"/>, once all of <paramref name="diagrams"/> are shown in it.</summary>
   static EditorInAWindow EditorOf(string markdown, int diagrams = 1)
   {
      var editor = new EditorInAWindow(markdown);
      editor.Window.RenderFramesUntil(() => CountOfDiagramsIn(editor) == diagrams);
      return editor;
   }

   static int CountOfDiagramsIn(EditorInAWindow editor) => editor.Blocks.Count(it => it.Contains("diagram \"", StringComparison.Ordinal));

   ///<summary>Where the diagram of <paramref name="description"/> is in the window: from the caret before it to the one after it.</summary>
   static Rect BoundsOfTheDiagram(EditorInAWindow editor, string description) => editor.BoundsOf(description)[0];

   public class of_a_class_diagram : In_an_editor_that_hides_the_code
   {
      readonly EditorInAWindow _editor = EditorOf($"‸{Markdown}");

      Rect Bounds => BoundsOfTheDiagram(_editor, ADiagram.Description);
      double TopOf(string text) => _editor.BoundsOf(text)[0].Top;

      [XFOnUIThread] public void it_is_between_the_texts_with_no_code() => _editor.Blocks.Must().SequenceEqual(["paragraph \"before\"", $"diagram \"{ADiagram.Description}\"", "paragraph \"after\""]);

      [XFOnUIThread] public void it_takes_less_room_than_with_its_code()
      {
         var written = EditorInAWindow.WithCodeBeingWritten($"before\n\n{ADiagram.Markdown[..^4]}‸\n```\n\nafter");
         written.Window.RenderFramesUntil(() => written.BoundsOf("after")[0].Top - written.BoundsOf("Order")[0].Top > 250);
         TopOf("after").Must().BeLessThan(written.BoundsOf("after")[0].Top - 80);
      }

      [XFOnUIThread] public void it_changes_nothing_of_the_document() => _editor.Editor.Document.Text.Must().Be(Markdown);
      [XFOnUIThread] public void its_code_is_the_text_that_an_application_searches_in() => _editor.Editor.PlainText.Value.Must().Be($"before\n{ADiagram.Description}\nafter");

      [XFOnUIThread] public void it_is_seen()
      {
         _editor.Editor.Background = Brushes.White;
         _editor.Window.RenderFrame().SaveForInspectionAs("A diagram in place of its code in an editor");
      }

      [XFOnUIThread] public void the_caret_after_it_is_on_its_right_and_as_high_as_it_is()
      {
         _editor.Press(PhysicalKey.ArrowDown);
         var before = _editor.Editor.CaretRectangle;
         _editor.Press(PhysicalKey.ArrowRight);
         var after = _editor.Editor.CaretRectangle;
         new { isToTheRight = after.Left > before.Left + 100, after.Top, isHigh = after.Height > 200 }.Must().Be(new { isToTheRight = true, before.Top, isHigh = true });
         _editor.Window.RenderFrame().SaveForInspectionAs("The caret after a diagram in an editor");
      }

      [XFOnUIThread] public void a_click_on_its_left_half_puts_the_caret_before_it()
      {
         _editor.Window.Click(Bounds.TopLeft + new Point(20, 60));
         _editor.Markdown.Must().Be(Markdown.Replace("classDiagram", "‸classDiagram", StringComparison.Ordinal));
      }

      [XFOnUIThread] public void a_click_on_its_right_half_puts_the_caret_after_it()
      {
         _editor.Window.Click(Bounds.TopRight + new Point(-20, 60));
         _editor.Markdown.Must().Be(Markdown.Replace("OrderLine", "OrderLine‸", StringComparison.Ordinal));
      }

      [XFOnUIThread] public void a_click_leaves_it_and_what_is_after_it_where_they_are()
      {
         var (bounds, after) = (Bounds, TopOf("after"));
         _editor.Window.Click(bounds.Center);
         (Bounds, TopOf("after")).Must().Be((bounds, after));
      }

      [XFOnUIThread] public void two_clicks_select_all_of_it()
      {
         var point = Bounds.Center;
         _editor.Window.Click(point);
         _editor.Window.Click(point);
         _editor.Markdown.Must().Be(Markdown.Replace(ADiagram.Description, $"⟦{ADiagram.Description}⟧", StringComparison.Ordinal));
         _editor.Window.RenderFrame().SaveForInspectionAs("A selected diagram in an editor");
      }

      [XFOnUIThread] public void the_arrow_down_key_goes_past_it_with_one_stop_at_it()
      {
         _editor.Press(PhysicalKey.ArrowDown);
         var atTheDiagram = _editor.Editor.Selection.Caret;
         _editor.Press(PhysicalKey.ArrowDown);
         (atTheDiagram, _editor.Markdown).Must().Be((_editor.RangeOf(ADiagram.Description).Start, $"before\n\n{ADiagram.Markdown}\n\n‸after"));
      }

      [XFOnUIThread] public void the_arrow_up_key_goes_past_it_with_one_stop_at_it()
      {
         _editor.Click("after").Press(PhysicalKey.Home).Press(PhysicalKey.ArrowUp, times: 2);
         _editor.Markdown.Must().Be($"‸{Markdown}");
      }

      [XFOnUIThread] public void the_Tab_key_at_it_does_nothing()
      {
         _editor.Press(PhysicalKey.ArrowDown).Press(PhysicalKey.Tab);
         _editor.Editor.Document.Text.Must().Be(Markdown);
      }

      [XFOnUIThread] public void it_stays_in_place_of_the_code_after_the_source_view_was_shown()
      {
         _editor.ShowTheSourceOf(Markdown.Insert(Markdown.IndexOf("Total", StringComparison.Ordinal), "‸"));
         _editor.Editor.ShowsSource = false;
         _editor.Window.RenderFrame();
         (CountOfDiagramsIn(_editor), _editor.Editor.Selection.Caret).Must().Be((1, _editor.RangeOf(ADiagram.Description).Start));
      }

      [XFOnUIThread] public void it_stays_in_place_of_the_code_in_another_theme()
      {
         _editor.Window.Theme = ThemeVariant.Dark;
         CountOfDiagramsIn(_editor).Must().Be(1);
         _editor.Window.RenderFrame();
         CountOfDiagramsIn(_editor).Must().Be(1);
      }

      ///<summary>As a word that a search has found is.</summary>
      [XFOnUIThread] public void a_highlight_over_a_word_of_its_code_is_behind_all_of_it()
      {
         var corner = PixelPoint.FromPoint(Bounds.BottomLeft + new Point(10, -15), scale: 1);
         var (without, area) = (_editor.Window.RenderFrame(), new PixelRect(corner, new PixelSize(100, 8)));
         _editor.Editor.Highlights = [new SourceHighlight(_editor.RangeOf("Total"), Brushes.Yellow)];
         _editor.Window.RenderFrame().PixelsThatDifferFrom(without, area).Sum().Must().Be(100 * 8);
      }

      [XFOnUIThread] public void a_link_over_a_word_of_its_code_is_not_shown()
      {
         var without = _editor.Window.RenderFrame().Fingerprint;
         _editor.Link("Total");
         _editor.Window.RenderFrame().Fingerprint.Must().Be(without);
      }
   }

   ///<summary>Such as a document that is opened with the caret where it was the last time, or a skill that is only a diagram.</summary>
   public class of_a_document_that_is_only_a_diagram : In_an_editor_that_hides_the_code
   {
      [XFOnUIThread] public void it_is_shown_with_the_caret_before_it() => EditorOf($"‸{ADiagram.Markdown}").Blocks.Must().SequenceEqual([$"diagram \"{ADiagram.Description}\""]);
      [XFOnUIThread] public void it_is_shown_with_the_caret_in_its_code() => EditorOf($"{ADiagram.Markdown[..30]}‸{ADiagram.Markdown[30..]}").Markdown.Must().Be(ADiagram.Markdown.Replace("classDiagram", "‸classDiagram", StringComparison.Ordinal));
   }

   public class of_a_diagram_that_is_wider_than_the_editor : In_an_editor_that_hides_the_code
   {
      readonly EditorInAWindow _editor = EditorOf($"‸before\n\n{ADiagram.MarkdownOfAWideOne}\n\nafter");
      readonly List<string> _opened = [];
      bool _isAskedByTheEditor;

      void Open(object? sender, OpenCodeBlockRequestedEventArgs request)
      {
         _isAskedByTheEditor = ReferenceEquals(sender, _editor.Editor);
         _opened.Add($"{request.CodeBlock.Language}: {request.CodeBlock.Text.Value}");
      }

      Point PointInTheDiagram => BoundsOfTheDiagram(_editor, ADiagram.DescriptionOfAWideOne).Center;

      [XFOnUIThread] public void a_click_on_it_has_the_application_open_its_code()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Window.Click(PointInTheDiagram);
         new { asked = _isAskedByTheEditor, opened = string.Join('|', _opened) }.Must().Be(new { asked = true, opened = $"mermaid: {ADiagram.DescriptionOfAWideOne}" });
      }

      [XFOnUIThread] public void a_click_on_it_puts_the_caret_beside_it_whether_or_not_the_application_opens_it()
      {
         var expected = _editor.RangeOf(ADiagram.DescriptionOfAWideOne);
         _editor.Window.Click(PointInTheDiagram - new Point(100, 0));
         var without = _editor.Editor.Selection.Caret;
         _editor.Click("before");
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Window.Click(PointInTheDiagram - new Point(100, 0));
         (without, _editor.Editor.Selection.Caret).Must().Be((expected.Start, expected.Start));
      }

      [XFOnUIThread] public void a_click_opens_nothing_once_the_application_no_longer_listens()
      {
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Editor.OpenCodeBlockRequested -= Open;
         _editor.Window.Click(PointInTheDiagram);
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void the_pointer_shows_that_it_can_be_clicked_only_while_the_application_opens_it()
      {
         var over = PointInTheDiagram;
         _editor.Window.MoveThePointerTo(over);
         var without = _editor.RenderedView.Cursor?.ToString();
         _editor.Editor.OpenCodeBlockRequested += Open;
         _editor.Window.MoveThePointerTo(over + new Point(1, 0));
         new { without, with = _editor.RenderedView.Cursor?.ToString() }.Must().Be(new { without = (string?)nameof(StandardCursorType.Ibeam), with = (string?)nameof(StandardCursorType.Hand) });
      }
   }

   ///<summary>What is written in the source view isn't written where the code would be hidden.</summary>
   [XFOnUIThread] public void it_is_in_place_of_code_that_a_person_was_writing_once_the_source_view_was_shown()
   {
      var editor = EditorInAWindow.WithCodeBeingWritten($"before\n\n{ADiagram.Markdown[..^4]}‸\n```\n\nafter");
      editor.Editor.ShowsSource = true;
      editor.Editor.ShowsSource = false;
      editor.Window.RenderFramesUntil(() => CountOfDiagramsIn(editor) == 1);
      editor.Markdown.Must().Be(Markdown.Replace("OrderLine", "OrderLine‸", StringComparison.Ordinal));
   }

   ///<summary>It's what the code last described, and not what it described when a person last wrote it.</summary>
   [XFOnUIThread] public void it_stays_below_code_that_somebody_else_has_changed_into_no_diagram()
   {
      var editor = EditorInAWindow.WithCodeBeingWritten($"before\n\n{ADiagram.InMarkdown("graph TD\none‸")}\n\nafter");
      editor.Window.RenderFramesUntil(() => editor.BoundsOf("after")[0].Top > 150);
      editor.Click("before");
      var document = editor.Editor.Document;
      document.Insert(editor.RangeOf("one").End, " --> two --> three --> four");
      editor.Window.RenderFramesUntil(() => CountOfDiagramsIn(editor) == 1);
      var height = BoundsOfTheDiagram(editor, "graph TD\none --> two --> three --> four").Height;
      document.Insert(editor.RangeOf("four").End, " }{");
      (editor.BoundsOf("after")[0].Top - editor.BoundsOf("four")[0].Bottom).Must().BeGreaterThan(height);
   }

   [XFOnUIThread] public void several_are_each_in_place_of_their_own_code() =>
      EditorOf($"‸{ADiagram.InMarkdown("graph TD\n    one")}\n\nbetween\n\n- {ADiagram.InMarkdown("graph TD\n    two").ReplaceLineEndings("\n  ")}", diagrams: 2).Blocks.Must().SequenceEqual(["diagram \"graph TD\n    one\"", "paragraph \"between\"", "• > diagram \"graph TD\n    two\""]);

   [XFOnUIThread] public void it_is_seen_in_a_list()
   {
      var editor = EditorOf($"‸The text before it.\n\n- An item\n\n  {ADiagram.Markdown.ReplaceLineEndings("\n  ")}\n\nThe text after it.");
      editor.Editor.Background = Brushes.White;
      editor.Window.RenderFrame().SaveForInspectionAs("A diagram in place of its code in a list in an editor");
   }
}
