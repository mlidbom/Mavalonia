using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

///<summary>An <see cref="EditorInAWindow"/> with a <see cref="SpellCheckerTestDouble"/>.</summary>
class SpellCheckingEditor
{
   ///<summary>The menu that is open, of whichever editor. It has no other place where it can be found. A closed one isn't kept here, as it would keep its editor alive.</summary>
   static MenuFlyout? _openMenu;

   static SpellCheckingEditor() => FlyoutBase.IsOpenProperty.Changed.AddClassHandler<MenuFlyout>((menu, _) => _openMenu = menu.IsOpen ? menu : _openMenu == menu ? null : _openMenu);

   readonly EditorInAWindow _editor;

   internal SpellCheckingEditor(string markdown, bool inTheSource = false, bool readsFrontMatter = false, ICodeFiles? codeFiles = null)
   {
      _openMenu = null;
      _editor = new EditorInAWindow(markdown, readsFrontMatter, codeFiles);
      if(inTheSource) _editor.ShowTheSourceOf(markdown);
      _editor.Editor.SpellChecker = SpellChecker;
      HeadlessWindow.DoWhatIsPending();
   }

   internal SpellCheckerTestDouble SpellChecker { get; } = new();
   internal MarkdownEditor Editor => _editor.Editor;
   internal HeadlessWindow Window => _editor.Window;
   internal string Markdown => _editor.Markdown;

   internal SpellCheckingEditor Type(string text) => Do(() => _editor.Type(text));
   internal SpellCheckingEditor Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None) => Do(() => _editor.Press(key, modifiers));
   internal SpellCheckingEditor PressAltEnter() => Press(PhysicalKey.Enter, RawInputModifiers.Alt);

   ///<summary>Puts the caret, or the selection, where it is in <paramref name="markdown"/>, the text of the document.</summary>
   internal SpellCheckingEditor GoTo(string markdown) => Do(() => Editor.Selection = MarkdownWithSelection.Parse(markdown).Selection);

   internal SpellCheckingEditor Do(Action action)
   {
      action();
      HeadlessWindow.DoWhatIsPending();
      return this;
   }

   ///<summary>Something else in the window that a person can go to. The editor still has the focus.</summary>
   internal TextBox PutABoxBesideIt()
   {
      var box = new TextBox();
      Window.Content = new Panel(); // The editor can't be put beside the box before it's out of the window.
      Window.Content = new StackPanel { Children = { box, Editor } };
      Do(Editor.FocusTheView);
      return box;
   }

   ///<summary>The menu that is open, as Alt+Enter and the menu key open one. Null when none is.</summary>
   internal MenuOfAControl? Menu => _openMenu is null ? null : new MenuOfAControl(Editor, _openMenu);

   ///<summary>For what is asserted: a failure shows all of its subject, and <see cref="Menu"/> is a whole window.</summary>
   internal bool IsMenuOpen => Menu is not null;

   ///<summary>Opens the menu with the keyboard, so that what is selected stays so.</summary>
   internal MenuOfAControl OpenTheWholeMenu()
   {
      Press(PhysicalKey.ContextMenu);
      return Menu!;
   }

   ///<summary>Those of <paramref name="words"/>, where each is first in the document, that are marked: that are drawn otherwise once the spelling isn't checked any more. It isn't afterwards.</summary>
   internal IReadOnlyList<string> Marked(params string[] words)
   {
      var withMarks = Window.RenderFrame();
      Editor.SpellChecker = null;
      var withoutMarks = Window.RenderFrame();
      return [..words.Where(it => withMarks.PixelsThatDifferFrom(withoutMarks, _editor.PixelsOf(it)).Any(count => count > 0))];
   }
}
