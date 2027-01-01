using Avalonia;
using Avalonia.Controls;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

///<remarks>What refers to the editor is done in methods that aren't asynchronous, as one that is keeps it alive for as long as the specification runs.</remarks>
public class An_editor_with_a_table_that_is_released
{
   ///<summary>Avalonia keeps what the button was pressed on alive for as long, to tell it if it's held.</summary>
   static readonly TimeSpan HoldDelay = TimeSpan.FromSeconds(0.5);

   static readonly Point Cell = new(15, 35);
   static readonly Point RowHandle = new(8, 35);

   readonly HeadlessWindow _window = new(new MarkdownEditor());
   readonly TextDocument _document = new("| b | c |\n|---|---|\n| 1 | 2 |");
   readonly WeakReference _editor;

   public An_editor_with_a_table_that_is_released() => _editor = Show(_document);

   [XFOnUIThread] public void while_a_tooltip_is_shown_is_not_kept_alive_by_it()
   {
      _window.MoveThePointerTo(Cell);
      IDesktop.Current.WaitUntil(() => _window.Seen<ToolTip>().Any(), "the tooltip is shown");
      IsKeptAliveOnceReleased().Must().BeFalse();
   }

   [XFOnUIThread] public void before_its_tooltip_is_shown_is_not_kept_alive_by_the_timer()
   {
      _window.MoveThePointerTo(Cell);
      IsKeptAliveOnceReleased().Must().BeFalse();
   }

   [XFOnUIThread] public async Task while_a_row_is_dragged_is_not_kept_alive_by_the_pointer()
   {
      _window.MoveThePointerTo(RowHandle);
      _window.DragAndHold(RowHandle, RowHandle + new Vector(0, 25));
      await Task.Delay(HoldDelay);
      IsKeptAliveOnceReleased().Must().BeFalse();
   }

   [XFOnUIThread] public void while_its_help_is_shown_is_not_kept_alive_by_that()
   {
      ShowTheHelp();
      IsKeptAliveOnceReleased().Must().BeFalse();
   }

   void ShowTheHelp()
   {
      ((MarkdownEditor)_editor.Target!).ShowHelp();
      HeadlessWindow.DoWhatIsPending();
   }

   WeakReference Show(TextDocument document)
   {
      var editor = new MarkdownEditor { Document = document };
      _window.Content = editor;
      editor.FocusTheView();
      _window.RenderFrame();
      return new WeakReference(editor);
   }

   ///<summary>While its document lives on.</summary>
   ///<remarks>Another editor gets the keyboard and the pointer, as Avalonia keeps the control that had them last alive until another does.</remarks>
   bool IsKeptAliveOnceReleased()
   {
      Show(new TextDocument());
      _window.ReleaseTheButton(RowHandle);
      _window.MoveThePointerTo(new Point(400, 400));
      var isKeptAlive = _window.IsKeptAlive(_editor);
      GC.KeepAlive(_document);
      return isKeptAlive;
   }
}
