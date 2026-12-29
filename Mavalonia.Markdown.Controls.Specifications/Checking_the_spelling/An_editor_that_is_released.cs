using System.Runtime.CompilerServices;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Checking_the_spelling;

///<summary>The spell checker is the application's, and outlives the editors.</summary>
public class An_editor_that_is_released
{
   readonly HeadlessWindow _window = new(new MarkdownEditor());
   readonly SpellCheckerTestDouble _spellChecker = new();

   [XFOnUIThread] public void is_not_kept_alive_by_its_spell_checker()
   {
      var isKeptAlive = _window.IsKeptAlive(ShownAndReleased());
      new { isKeptAlive, _spellChecker.IsFollowed }.Must().Satisfy(it => it is { isKeptAlive: false, IsFollowed: false });
   }

   ///<remarks>Another gets the keyboard, as Avalonia keeps the control that had it last alive until another does.</remarks>
   [MethodImpl(MethodImplOptions.NoInlining)]
   WeakReference ShownAndReleased()
   {
      var editor = new MarkdownEditor { Document = { Text = "teh one" }, SpellChecker = _spellChecker };
      _window.Content = editor;
      editor.FocusTheView();
      _window.RenderFrame();

      var another = new MarkdownEditor();
      _window.Content = another;
      another.FocusTheView();
      return new WeakReference(editor);
   }
}
