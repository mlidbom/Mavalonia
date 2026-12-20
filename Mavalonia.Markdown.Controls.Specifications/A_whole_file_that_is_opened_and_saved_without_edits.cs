using Avalonia.Media;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>
/// A file, such as a rule or a skill that an application edits whole, is opened in the editor, looked at in both views, searched in, and saved without edits:
/// its text, and so its bytes, come back as they were, whatever its line breaks.
///</summary>
public class A_whole_file_that_is_opened_and_saved_without_edits
{
   const string File = """
                       ---
                       name: a-skill
                       description: What it is for.
                       ---

                       # A skill

                       Some **bold** text, and `code`.\
                       A line after a hard break.

                       - an item
                         - an item inside it
                       1. a numbered item

                       > A quote
                       > on two lines.

                       | A | B |
                       |---|---|
                       | 1 | 2 |

                       ```csharp
                       var x = 1;
                       ```

                       """ + "Trailing spaces   \n\tand a tab.\n";

   static string Saved(string file)
   {
      var editor = new EditorInAWindow(new TextDocument(file));
      editor.Window.RenderFrame();
      FindAndShow("item", editor.Editor);
      editor.Editor.ShowsSource = true;
      editor.Window.RenderFrame();
      FindAndShow("quote", editor.Editor);
      editor.Editor.ShowsSource = false;
      editor.Window.RenderFrame();
      return editor.Editor.Document.Text;
   }

   ///<summary>Highlights each <paramref name="text"/> that the rendered view shows, and selects and brings into view the last of them, as a find bar does.</summary>
   static void FindAndShow(string text, MarkdownEditor editor)
   {
      var plainText = editor.PlainText;
      var found = Enumerable.Range(0, plainText.Value.Length).Where(it => plainText.Value.AsSpan(it).StartsWith(text, StringComparison.Ordinal))
                            .Select(it => plainText.SourceOf(new PlainTextRange(it, text.Length)))
                            .ToList();
      editor.Highlights = [..found.Select(it => new SourceHighlight(it, Brushes.Yellow))];
      editor.Selection = new TextSelection(found[^1].Start, found[^1].End);
      editor.BringTheSelectionIntoView();
   }

   [XFOnUIThread] public void with_Windows_line_breaks_comes_back_as_it_was() => Saved(File.ReplaceLineEndings("\r\n")).Must().Be(File.ReplaceLineEndings("\r\n"));
   [XFOnUIThread] public void with_Unix_line_breaks_comes_back_as_it_was() => Saved(File.ReplaceLineEndings("\n")).Must().Be(File.ReplaceLineEndings("\n"));

   [XFOnUIThread] public void with_both_comes_back_as_it_was()
   {
      var mixed = string.Join("", File.ReplaceLineEndings("\n").Split('\n').Select((line, number) => line + (number % 2 == 0 ? "\r\n" : "\n")));
      Saved(mixed).Must().Be(mixed);
   }
}
