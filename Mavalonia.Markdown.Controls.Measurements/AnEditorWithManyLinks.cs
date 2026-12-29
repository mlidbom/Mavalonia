using Avalonia.Controls;
using Avalonia.Headless;
using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Controls.Measurements;

///<summary>A window with one <see cref="MarkdownEditor"/> of a long document in it, in the middle of which a person types.</summary>
class AnEditorWithManyLinks
{
   readonly Window _window;
   readonly MarkdownEditor _editor;

   internal AnEditorWithManyLinks(string markdown, bool showsSource)
   {
      _editor = new MarkdownEditor { Document = new TextDocument(markdown), ShowsSource = showsSource };
      _window = new Window { Width = 800, Height = 900, Content = _editor };
      _window.Show();
      var middle = markdown.IndexOf("\n\n", markdown.Length / 2, StringComparison.Ordinal);
      _editor.Selection = new(middle, middle);
      _editor.FocusTheView();
      _editor.BringTheSelectionIntoView();
      Draw();
   }

   ///<summary>Shows a link over each name of code in the text.</summary>
   internal void LinkTheNamesOfCode()
   {
      var text = _editor.PlainText;
      _editor.Links = [..ADocumentWithManyLinks.LinksIn(text).Select(it => new SourceLink(text.SourceOf(it.Range), it.Target))];
      Draw();
   }

   internal void CheckTheSpelling()
   {
      _editor.SpellChecker = new ASpellCheckerOfFewWords();
      Draw();
   }

   internal int CountOfLinks => _editor.Links.Count;

   internal void TypeAChar()
   {
      _window.KeyTextInput("a");
      Draw();
   }

   void Draw()
   {
      MeasuredApplication.DoWhatIsPending();
      _window.CaptureRenderedFrame()?.Dispose();
   }

   internal void Close() => _window.Close();
}
