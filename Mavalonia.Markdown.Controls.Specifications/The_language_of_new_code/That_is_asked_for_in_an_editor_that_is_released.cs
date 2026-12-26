using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class That_is_asked_for_in_an_editor_that_is_released
{
   readonly HeadlessWindow _window = new(new Panel());
   readonly TextDocument _document = new() { UndoStack = { SizeLimit = 0 } }; // What can be undone keeps any editor alive that the document was edited in: see the bug comment at MarkdownEditor.OnDetachedFromVisualTree.
   readonly ObservableCollection<string> _added = [];

   [XFOnUIThread] public void does_not_keep_the_editor_alive_with_the_document_or_the_added_languages()
   {
      var editor = UsedAndReleased();
      for(var attempt = 0; attempt < 5 && editor.IsAlive; attempt++)
      {
         _window.RenderFrame();
         GC.Collect();
         GC.WaitForPendingFinalizers();
      }

      GC.KeepAlive(_document);
      GC.KeepAlive(_added);
      editor.IsAlive.Must().BeFalse();
   }

   ///<remarks>Another takes its place, as Avalonia keeps the control that had the focus last alive until another gets it.</remarks>
   WeakReference UsedAndReleased()
   {
      var released = new WeakReference(UseOneFor(_document, _added));
      UseOneFor(new TextDocument(), []);
      return released;
   }

   MarkdownEditor UseOneFor(TextDocument document, ObservableCollection<string> added)
   {
      var editor = new MarkdownEditor { Document = document, AddedCodeLanguages = added };
      _window.Content = editor;
      editor.FocusTheView();
      _window.Type("```zig");
      _window.Press(PhysicalKey.Enter, times: 2);
      document.Text.Must().Be("```zig\n\n```");
      return editor;
   }
}
