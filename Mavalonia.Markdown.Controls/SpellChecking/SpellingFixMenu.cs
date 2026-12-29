using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Mavalonia.Markdown.Controls.Menus;

namespace Mavalonia.Markdown.Controls.SpellChecking;

///<summary>The menu that <see cref="MarkdownEditor.FixSpellingGesture"/> opens, with nothing but the <see cref="SpellingFixes"/> of the word that the caret is in.</summary>
sealed class SpellingFixMenu : PointAnchoredMenu
{
   readonly MarkdownEditor _editor;

   internal SpellingFixMenu(MarkdownEditor editor, IEnumerable<Control> fixes)
   {
      _editor = editor;
      foreach(var fix in fixes) Items.Add(fix);
   }

   ///<summary>Opens it below the caret with its first item selected, so that Enter chooses that.</summary>
   internal void Show()
   {
      Corner = _editor.CaretRectangle.BottomLeft;
      ShowAt(_editor);
      Items.OfType<MenuCommand>().First().Focus(NavigationMethod.Directional);
   }

   protected override Control CreatePresenter()
   {
      var presenter = base.CreatePresenter();
      presenter.AddHandler(InputElement.KeyDownEvent, IgnoreOpeningKeys, RoutingStrategies.Tunnel); // Before the items.
      return presenter;
   }

   ///<summary>A person who holds the keys down that open the menu presses them again and again, and an item takes Alt+Enter for Enter: the first would be chosen before they have seen it.</summary>
   void IgnoreOpeningKeys(object? sender, KeyEventArgs e)
   {
      if(_editor.FixSpellingGesture?.Matches(e) == true) e.Handled = true;
   }
}
