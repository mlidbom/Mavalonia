using Avalonia.Controls;
using Avalonia.Input;
using Mavalonia.Markdown.Controls.Menus;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>The menu that <see cref="MarkdownEditor.FixSpellingGesture"/> opens, with nothing but the <see cref="SpellingFixes"/> of the word that the caret is in.</summary>
sealed class SpellingFixMenu : MenuAtAPoint
{
   internal SpellingFixMenu(IEnumerable<Control> fixes)
   {
      foreach(var fix in fixes) Items.Add(fix);
   }

   ///<summary>Opens it with its first item selected, so that Enter chooses that.</summary>
   internal void ShowBelowTheCaretOf(MarkdownEditor editor)
   {
      Corner = editor.CaretRectangle.BottomLeft;
      ShowAt(editor);
      Items.OfType<MenuCommand>().First().Focus(NavigationMethod.Directional);
   }
}
