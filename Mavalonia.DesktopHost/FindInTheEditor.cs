using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Immutable;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.DesktopHost;

///<summary>
/// Finds text in a <see cref="MarkdownEditor"/> as an application's find bar does: highlights where it is in the view that is shown, as a person edits,<br/>
/// and selects the next with F3 or Enter, and the one before with Shift+F3. Ctrl+F goes to the box that it's typed in, and Escape back to the editor.
///</summary>
sealed class FindInTheEditor
{
   static readonly IBrush Found = new ImmutableSolidColorBrush(Colors.Gold, 0.45);

   readonly MarkdownEditor _editor;
   readonly TextBox _box;

   internal FindInTheEditor(MarkdownEditor editor, TextBox box, TextDocument document, TopLevel window)
   {
      _editor = editor;
      _box = box;
      box.TextChanged += (_, _) => FindAnew();
      document.TextChanged += (_, _) => FindAnew();
      editor.PropertyChanged += (_, change) =>
      {
         if(change.Property == MarkdownEditor.ShowsSourceProperty || change.Property == MarkdownEditor.ReadsFrontMatterProperty) FindAnew();
      };
      window.AddHandler(InputElement.KeyDownEvent, TakeTheKeysOfFinding, RoutingStrategies.Tunnel); // Before the box and the editor, so that the keys are the find bar's wherever the focus is.
   }

   void TakeTheKeysOfFinding(object? sender, KeyEventArgs press)
   {
      if(ActionOf(press) is not {} action) return;

      press.Handled = true;
      action();
   }

   Action? ActionOf(KeyEventArgs press) => (press.Key, press.KeyModifiers, _box.IsFocused) switch
   {
      (Key.F, KeyModifiers.Control, _) => GoToTheBox,
      (Key.F3, KeyModifiers.None, _) or (Key.Enter, KeyModifiers.None, true) => SelectTheNext,
      (Key.F3, KeyModifiers.Shift, _) or (Key.Enter, KeyModifiers.Shift, true) => SelectTheOneBefore,
      (Key.Escape, KeyModifiers.None, true) => _editor.FocusTheView,
      _ => null
   };

   void GoToTheBox()
   {
      _box.Focus();
      _box.SelectAll();
   }

   void FindAnew() => _editor.Highlights = string.IsNullOrEmpty(_box.Text) ? [] : [..WhereItIs(_box.Text).Select(it => new SourceHighlight(it, Found))];

   ///<summary>Where <paramref name="text"/> is in what the view that is shown shows: the markdown in the source view, and the text without markup in the rendered view.</summary>
   IEnumerable<SourceRange> WhereItIs(string text)
   {
      if(_editor.ShowsSource) return StartsOf(text, _editor.Document.Text).Select(it => new SourceRange(it, it + text.Length));

      var plainText = _editor.PlainText;
      return StartsOf(text, plainText.Value).Select(it => plainText.SourceOf(new PlainTextRange(it, text.Length)));
   }

   static IEnumerable<int> StartsOf(string text, string shown)
   {
      for(var start = shown.IndexOf(text, StringComparison.OrdinalIgnoreCase); start >= 0; start = shown.IndexOf(text, start + text.Length, StringComparison.OrdinalIgnoreCase))
         yield return start;
   }

   void SelectTheNext()
   {
      if(_editor.Highlights is not [_, ..] found) return;

      var after = _editor.Selection.End;
      Select(found.Select(it => it.Range).FirstOrDefault(it => it.Start >= after, found[0].Range));
   }

   void SelectTheOneBefore()
   {
      if(_editor.Highlights is not [_, ..] found) return;

      var before = _editor.Selection.Start;
      Select(found.Select(it => it.Range).LastOrDefault(it => it.Start < before, found[^1].Range));
   }

   void Select(SourceRange found)
   {
      _editor.Selection = new TextSelection(found.Start, found.End);
      _editor.BringTheSelectionIntoView();
   }
}
