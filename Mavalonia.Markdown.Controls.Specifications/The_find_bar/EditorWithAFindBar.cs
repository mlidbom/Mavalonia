using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

///<summary>A <see cref="MarkdownEditor"/> that a person is writing in, with a <see cref="FindBar"/> above it. What it edits is said as in an <see cref="EditorInAWindow"/>.</summary>
class EditorWithAFindBar
{
   readonly EditorInAWindow _editor;

   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="showsSource">The editor's <see cref="MarkdownEditor.ShowsSource"/>.</param>
   internal EditorWithAFindBar(string markdown, bool showsSource = false)
   {
      _editor = new EditorInAWindow(markdown) { Window = { Content = new Panel() } }; // The editor can't be put beside the bar before it's out of the window.
      FindBar = new FindBar { Editor = _editor.Editor, [DockPanel.DockProperty] = Dock.Top };
      _editor.Window.Content = AllOfTheWindow = new DockPanel { Children = { FindBar, _editor.Editor } };
      Editor.ShowsSource = showsSource;
      Editor.FocusTheView();
   }

   internal FindBar FindBar { get; }
   internal DockPanel AllOfTheWindow { get; }
   internal MarkdownEditor Editor => _editor.Editor;
   internal HeadlessWindow Window => _editor.Window;
   internal string Markdown => _editor.Markdown;

   internal TextBox Box => FindBar.GetVisualDescendants().OfType<TextBox>().Single();

   ///<summary>What the bar says of the matches. Null while it isn't seen.</summary>
   internal string? Says => FindBar.IsEffectivelyVisible ? FindBar.GetVisualDescendants().OfType<TextBlock>().Single(it => it.Name == "CountOfMatches").Text : null;

   ///<summary>What gets the keys that are pressed next.</summary>
   internal PartWithTheFocus Focused => Box.IsFocused ? PartWithTheFocus.Box
                                        : Editor.IsKeyboardFocusWithin ? PartWithTheFocus.Editor
                                        : PartWithTheFocus.Other;

   internal FindBarAsSeen State => new(FindBar.IsEffectivelyVisible ? Box.Text ?? "" : null, Says, Focused);

   internal EditorWithAFindBar Type(string text)
   {
      _editor.Type(text);
      return this;
   }

   internal EditorWithAFindBar Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      _editor.Press(key, modifiers, times);
      return this;
   }

   internal EditorWithAFindBar PressCtrlF() => Press(PhysicalKey.F, RawInputModifiers.Control);

   ///<summary>Presses Ctrl+F and types <paramref name="text"/>.</summary>
   internal EditorWithAFindBar Find(string text) => PressCtrlF().Type(text);

   ///<summary>Clicks the button of the bar that programs that help people call <paramref name="description"/>.</summary>
   internal EditorWithAFindBar ClickTheButton(string description)
   {
      Window.ClickTheCenterOf(FindBar.GetVisualDescendants().OfType<Button>().Single(it => AutomationProperties.GetName(it) == description));
      return this;
   }

   internal EditorWithAFindBar Edit(TextDocument document)
   {
      Editor.Document = document;
      HeadlessWindow.DoWhatIsPending();
      return this;
   }

   ///<summary>Which of <paramref name="markdown"/>, each where it's first in the document, <see cref="FindBar.MatchBrush"/> is drawn behind any of.</summary>
   internal IReadOnlyList<string> Highlighted(params string[] markdown)
   {
      var red = FrameWith(Brushes.Red);
      var lime = FrameWith(Brushes.Lime);
      return [..markdown.Where(it => red.PixelsThatDifferFrom(lime, _editor.PixelsOf(it)).Any(pixels => pixels > 0))];

      RenderedFrame FrameWith(IBrush brush)
      {
         FindBar.MatchBrush = brush;
         return Window.RenderFrame();
      }
   }
}
