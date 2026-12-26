using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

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

   internal MarkdownEditor Editor => _editor.Editor;
   internal HeadlessWindow Window => _editor.Window;
   internal string Markdown => _editor.Markdown;

   Visual Everything => TopLevel.GetTopLevel(Editor)!;

   TextBox? TextBoxOrNull => Everything.GetVisualDescendants().OfType<TextBox>().SingleOrDefault(it => AutomationProperties.GetName(it) == "Language of the code");

   internal TextBox TextBox => TextBoxOrNull ?? throw new InvalidOperationException("It doesn't ask for a language.");

   internal bool IsAsking => TextBoxOrNull is not null;

   ///<summary>All of the box: what it's typed in, and the list or what it says instead.</summary>
   internal UserControl Box => TextBox.FindAncestorOfType<UserControl>()!;

   internal Rect Bounds => BoundsOf(Box);

   internal Rect BoundsOf(Control control) => new(Window.PointOf(control, default), control.Bounds.Size);

   internal ListBox List => Box.GetVisualDescendants().OfType<ListBox>().Single();

   ///<summary>What a person sees of the box. Null while there is none.</summary>
   internal LanguageBoxAsSeen? Seen => IsAsking ? new LanguageBoxAsSeen(TextBox.Text ?? "", Selected, Says) : null;

   ///<summary>The language that is selected in the list, as it's <see cref="Listed"/>. Null when none is, and while the box shows no list.</summary>
   string? Selected => List is { IsEffectivelyVisible: true, SelectedItem: not null } ? TextOf(List.ContainerFromIndex(List.SelectedIndex)!) : null;

   ///<summary>What the box says in place of the list. Null while it shows the list.</summary>
   string? Says => List.IsEffectivelyVisible ? null : TextsIn(Box).Where(it => it.FindAncestorOfType<TextBox>() is null).Select(it => it.Text!).DefaultIfEmpty().Aggregate((all, it) => $"{all} {it}");

   ///<summary>Every language that the list has, from the first to the last, also those that a person has to scroll to.</summary>
   internal IReadOnlyList<string> Listed => [..Items.Select(TextOf)];

   ///<summary>As <see cref="Listed"/>, but only what people call them.</summary>
   internal IReadOnlyList<string> ListedNames => [..Items.Select(it => TextsIn(it).First().Text!)];

   ///<summary>The items of the list, from the first to the last. Each is there only while it's looked at, as the list is scrolled to one after another. None while the box shows no list.</summary>
   IEnumerable<Control> Items => Enumerable.Range(0, List.IsEffectivelyVisible ? List.ItemCount : 0).Select(ItemAt);

   Control ItemAt(int number)
   {
      List.ScrollIntoView(number);
      Editor.UpdateLayout();
      return List.ContainerFromIndex(number)!;
   }

   ///<summary>An item as it's seen: the name, and then the word that the fence gets where that is another.</summary>
   static string TextOf(Control item) => string.Join(' ', TextsIn(item).Select(it => it.Text).Where(it => !string.IsNullOrEmpty(it)));

   static IEnumerable<TextBlock> TextsIn(Visual visual) => visual.GetVisualDescendants().OfType<TextBlock>().Where(it => it.IsEffectivelyVisible);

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
      Window.ClickTheCenterOf(ItemListedAs(listed));
      return this;
   }

   ///<summary>Clicks the ✕ of the language that is listed as <paramref name="listed"/>.</summary>
   internal EditorThatAsksForALanguage RemoveFromTheList(string listed)
   {
      Window.ClickTheCenterOf(RemovalOf(listed)!);
      return this;
   }

   internal Button? RemovalOf(string listed) => ItemListedAs(listed).GetVisualDescendants().OfType<Button>().SingleOrDefault(it => it.IsEffectivelyVisible);

   Control ItemListedAs(string listed) => Items.First(it => TextOf(it) == listed);
}
