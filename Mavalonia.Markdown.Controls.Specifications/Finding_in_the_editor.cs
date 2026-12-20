using Avalonia;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>What an application's find bar does with a <see cref="MarkdownEditor"/>: searches what is seen, highlights what it finds, and steps through it with F3 while a person edits.</summary>
public class Finding_in_the_editor
{
   const string Markdown = "# one\n\na **two** b‸\n\n- three two";
   readonly EditorInAWindow _editor = new(Markdown);

   ///<summary>Where <paramref name="text"/> is first in <paramref name="plainText"/>, as markdown of the document.</summary>
   static SourceRange SourceOfTheFirst(string text, PlainText plainText) => plainText.SourceOf(new PlainTextRange(plainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length));

   string MarkdownOf(SourceRange range) => _editor.Editor.Document.Text[range.Start..range.End];

   [XFOnUIThread] public void the_plain_text_is_the_text_that_the_rendered_view_shows() => _editor.Editor.PlainText.Value.Must().Be("one\na two b\nthree two");
   [XFOnUIThread] public void what_is_found_in_the_plain_text_is_shown_from_the_markdown_of_it() => MarkdownOf(SourceOfTheFirst("two b", _editor.Editor.PlainText)).Must().Be("two** b");

   [XFOnUIThread] public void the_plain_text_is_of_what_is_typed_already_as_the_document_tells_of_the_change()
   {
      var whenTold = new List<string>();
      _editor.Editor.Document.TextChanged += (_, _) => whenTold.Add(_editor.Editor.PlainText.Value);
      _editor.Type("X");
      whenTold.Must().SequenceEqual(["one\na two bX\nthree two"]);
   }

   [XFOnUIThread] public void the_plain_text_is_of_what_is_typed_in_the_source_view()
   {
      _editor.Editor.ShowsSource = true;
      _editor.Type("X");
      _editor.Editor.PlainText.Value.Must().Be("one\na two bX\nthree two");
   }

   [XFOnUIThread] public void the_plain_text_is_of_the_document_of_an_editor_that_is_in_no_window() =>
      new MarkdownEditor { Document = new TextDocument("a **b**") }.PlainText.Value.Must().Be("a b");

   [XFOnUIThread] public void what_is_found_is_selected_as_the_selection_is_set_to_it()
   {
      _editor.Editor.Selection = SelectionOf(SourceOfTheFirst("two", _editor.Editor.PlainText));
      _editor.Markdown.Must().Be("# one\n\na **⟦two⟧** b\n\n- three two");
   }

   static TextSelection SelectionOf(SourceRange range) => new(range.Start, range.End);

   ///<summary>Such as one that edits a skill, which starts with front matter. Its plain text is read as its rendered view reads the markdown, also while it's in no window.</summary>
   public class in_an_editor_that_reads_front_matter
   {
      const string Skill = "---\nname: a-skill\n---\n\n# A skill\n\nSome **bold** text.";

      static MarkdownEditor InNoWindow() => new() { Document = new TextDocument(Skill), ReadsFrontMatter = true };

      [XFOnUIThread] public void the_plain_text_is_what_the_rendered_view_shows() =>
         new EditorInAWindow(Skill + "‸", readsFrontMatter: true).Editor.PlainText.Value.Must().Be("name: a-skill\nA skill\nSome bold text.");

      [XFOnUIThread] public void the_plain_text_is_what_the_rendered_view_shows_also_while_the_editor_is_in_no_window() =>
         InNoWindow().PlainText.Value.Must().Be(new EditorInAWindow(Skill + "‸", readsFrontMatter: true).Shown);

      [XFOnUIThread] public void what_is_found_in_the_front_matter_is_shown_from_the_markdown_of_it()
      {
         var source = SourceOfTheFirst("a-skill", InNoWindow().PlainText);
         Skill[source.Start..source.End].Must().Be("a-skill");
      }
   }

   public class in_a_document_that_is_longer_than_the_editor : Finding_in_the_editor
   {
      readonly EditorInAWindow _long = new("‸" + string.Join("\n\n", Enumerable.Range(0, 100).Select(it => $"paragraph {it}")));

      ///<summary>The caret is at the end of what is selected. The editor tells where it is: outside of the editor's bounds while it's scrolled out of sight.</summary>
      (Rect Caret, Rect Editor) WhereTheCaretIs => (_long.Editor.CaretRectangle, new Rect(_long.Editor.Bounds.Size));

      ///<summary>Selects <paramref name="text"/> and brings it into view, and lets the window lay itself out where it's scrolled to, as it does before it's drawn.</summary>
      void SelectAndBringIntoView(string text)
      {
         _long.Editor.Selection = SelectionOf(_long.RangeOf(text));
         _long.Editor.BringTheSelectionIntoView();
         HeadlessWindow.DoWhatIsPending();
      }

      [XFOnUIThread] public void what_is_selected_far_down_is_not_seen_before_it_is_brought_into_view()
      {
         _long.Editor.Selection = SelectionOf(_long.RangeOf("paragraph 90"));
         WhereTheCaretIs.Must().Satisfy(it => !it.Editor.Contains(it.Caret));
      }

      [XFOnUIThread] public void what_is_selected_far_down_is_seen_once_it_is_brought_into_view()
      {
         SelectAndBringIntoView("paragraph 90");
         WhereTheCaretIs.Must().Satisfy(it => it.Editor.Contains(it.Caret));
      }

      [XFOnUIThread] public void what_is_selected_far_down_in_the_source_view_is_seen_once_it_is_brought_into_view()
      {
         _long.Editor.ShowsSource = true;
         SelectAndBringIntoView("paragraph 90");
         WhereTheCaretIs.Must().Satisfy(it => it.Editor.Contains(it.Caret));
      }

      [XFOnUIThread] public void what_is_selected_far_up_is_seen_once_it_is_brought_into_view()
      {
         SelectAndBringIntoView("paragraph 90");
         SelectAndBringIntoView("paragraph 3");
         WhereTheCaretIs.Must().Satisfy(it => it.Editor.Contains(it.Caret));
      }
   }

   ///<summary>
   /// The source view is AvaloniaEdit's, whose own search box takes Ctrl+F, F3 and Shift+F3. An application that steps through what it has found with them
   /// takes them first, in the tunnel phase, as it does any key that the editor uses.
   ///</summary>
   public class an_application_that_takes_Ctrl_F_F3_and_Shift_F3_in_the_tunnel_phase : Finding_in_the_editor
   {
      readonly List<KeyGesture> _taken = [];

      public an_application_that_takes_Ctrl_F_F3_and_Shift_F3_in_the_tunnel_phase() => _editor.Editor.AddHandler(InputElement.KeyDownEvent, TakeTheKeysOfFinding, RoutingStrategies.Tunnel);

      void TakeTheKeysOfFinding(object? sender, KeyEventArgs press)
      {
         if(!TheKeys.Any(it => it.Matches(press))) return;

         _taken.Add(new KeyGesture(press.Key, press.KeyModifiers));
         press.Handled = true;
      }

      static readonly KeyGesture[] TheKeys = [new(Key.F, KeyModifiers.Control), new(Key.F3), new(Key.F3, KeyModifiers.Shift)];

      IReadOnlyList<KeyGesture> TakenOfThemAll()
      {
         _editor.Press(PhysicalKey.F, RawInputModifiers.Control).Press(PhysicalKey.F3).Press(PhysicalKey.F3, RawInputModifiers.Shift);
         return _taken;
      }

      [XFOnUIThread] public void gets_them_in_the_rendered_view() => TakenOfThemAll().Must().SequenceEqual(TheKeys);

      [XFOnUIThread] public void gets_them_in_the_source_view()
      {
         _editor.Editor.ShowsSource = true;
         TakenOfThemAll().Must().SequenceEqual(TheKeys);
      }

      [XFOnUIThread] public void leaves_the_search_box_of_the_source_view_closed()
      {
         _editor.Editor.ShowsSource = true;
         TakenOfThemAll();
         _editor.Editor.GetVisualDescendants().OfType<TextEditor>().Single().SearchPanel.IsClosed.Must().BeTrue();
      }

      [XFOnUIThread] public void leaves_the_markdown_as_it_is()
      {
         TakenOfThemAll();
         _editor.Markdown.Must().Be(Markdown);
      }
   }
}
