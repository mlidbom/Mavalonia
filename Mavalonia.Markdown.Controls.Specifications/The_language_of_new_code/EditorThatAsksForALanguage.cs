using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>A <see cref="MarkdownEditor"/> in which a person types code, and the box in which it asks for the language of that. What it edits is said as in an <see cref="EditorInAWindow"/>.</summary>
class EditorThatAsksForALanguage
{
   readonly EditorInAWindow _editor;

   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="added">The languages that are added to the list already.</param>
   internal EditorThatAsksForALanguage(string markdown = "‸", params string[] added) : this(new EditorInAWindow(markdown), added) {}

   ///<summary>Another editor of <paramref name="document"/>, with the caret at its end.</summary>
   internal EditorThatAsksForALanguage(TextDocument document) : this(new EditorInAWindow(document), []) {}

   EditorThatAsksForALanguage(EditorInAWindow editor, string[] added)
   {
      _editor = editor;
      Editor.AddedCodeLanguages = [..added]; // Not the one that all editors share, which would go on to the next specification.
   }

   ///<summary>One in which a person has just typed a fence, which it asks for the language of.</summary>
   internal static EditorThatAsksForALanguage AfterAFence(string markdown = "‸", params string[] added) => new EditorThatAsksForALanguage(markdown, added).Type("```");

   ///<summary>As <see cref="AfterAFence"/>, with the fence at the bottom of the window, which has no room for the box below it.</summary>
   internal static EditorThatAsksForALanguage AfterAFenceAtTheBottomOfTheWindow() => AfterAFence(string.Join("\n\n", Enumerable.Repeat("a", 17)) + "\n\n‸");

   internal MarkdownEditor Editor => _editor.Editor;
   internal HeadlessWindow Window => _editor.Window;
   internal string Markdown => _editor.Markdown;

   TextBox? TextBoxOrNull => Window.Seen<TextBox>().SingleOrDefault(it => AutomationProperties.GetName(it) == "Language of the code");

   internal TextBox TextBox => TextBoxOrNull ?? throw new InvalidOperationException("It doesn't ask for a language.");

   internal bool IsAsking => TextBoxOrNull is not null;

   ///<summary>All of the box: what it's typed in, and the list or what it says instead.</summary>
   internal UserControl Box => TextBox.FindAncestorOfType<UserControl>()!;

   internal Rect Bounds => BoundsOf(Box);

   internal Rect BoundsOf(Control control) => new(Window.PointOf(control, default), control.Bounds.Size);

   internal LanguageBoxPlacement Placement => new(Caret: Editor.CaretRectangle.Translate(Window.PointOf(Editor, default)),
                                                  Box: Bounds,
                                                  TextBox: BoundsOf(TextBox),
                                                  List: BoundsOf(List),
                                                  WindowSize: Window.Size,
                                                  IsWindowOfItsOwn: TopLevel.GetTopLevel(Box) != TopLevel.GetTopLevel(Editor));

   internal ListBox List => Box.GetVisualDescendants().OfType<ListBox>().Single();

   LanguageList Languages => new(List);

   ///<inheritdoc cref="LanguageList.Listed"/>
   internal IReadOnlyList<string> Listed => Languages.Listed;

   ///<inheritdoc cref="LanguageList.ListedNames"/>
   internal IReadOnlyList<string> ListedNames => Languages.ListedNames;

   ///<summary>What a person sees of the box. Null while there is none.</summary>
   internal LanguageBoxAsSeen? Seen => IsAsking ? new LanguageBoxAsSeen(TextBox.Text ?? "", Languages.Selected, Says) : null;

   ///<summary>What the box says in place of the list. Null while it shows the list.</summary>
   string? Says => Languages.IsShown ? null : Box.GetVisibleDescendants<TextBlock>().Where(it => it.FindAncestorOfType<TextBox>() is null).Select(it => it.Text!).DefaultIfEmpty().Aggregate((all, it) => $"{all} {it}");

   ///<summary>Puts the editor in <paramref name="panel"/>, after what that has already, shows that in the window instead, and gives the editor the keyboard.</summary>
   internal EditorThatAsksForALanguage PutIn(Panel panel)
   {
      Window.Content = new Panel(); // The editor can't be put in another panel before it's out of the window.
      panel.Children.Add(Editor);
      Window.Content = panel;
      Editor.FocusTheView();
      return this;
   }

   internal EditorThatAsksForALanguage Type(string text)
   {
      _editor.Type(text);
      return this;
   }

   internal EditorThatAsksForALanguage Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      _editor.Press(key, modifiers, times);
      return this;
   }

   internal EditorThatAsksForALanguage PressEnter() => Press(PhysicalKey.Enter);
   internal EditorThatAsksForALanguage PressEscape() => Press(PhysicalKey.Escape);
   internal EditorThatAsksForALanguage Undo() => Press(PhysicalKey.Z, RawInputModifiers.Control);
   internal EditorThatAsksForALanguage Redo() => Press(PhysicalKey.Y, RawInputModifiers.Control);

   ///<summary>Pastes <paramref name="text"/> with the keys.</summary>
   internal async Task<EditorThatAsksForALanguage> Paste(string text, RawInputModifiers modifiers = RawInputModifiers.Control)
   {
      await Window.PutOnTheClipboard(text);
      Press(PhysicalKey.V, modifiers);
      await Task.Yield();
      HeadlessWindow.DoWhatIsPending();
      return this;
   }

   ///<summary>Clicks the language that is listed as <paramref name="listed"/>.</summary>
   internal EditorThatAsksForALanguage ClickInTheList(string listed)
   {
      IDesktop.Current.Mouse.Click(Languages.ItemListedAs(listed));
      return this;
   }

   ///<summary>Clicks the ✕ of the language that is listed as <paramref name="listed"/>.</summary>
   internal EditorThatAsksForALanguage RemoveFromTheList(string listed)
   {
      IDesktop.Current.Mouse.Click(RemovalOf(listed)!);
      return this;
   }

   ///<inheritdoc cref="LanguageList.RemovalOf"/>
   internal Button? RemovalOf(string listed) => Languages.RemovalOf(listed);
}
