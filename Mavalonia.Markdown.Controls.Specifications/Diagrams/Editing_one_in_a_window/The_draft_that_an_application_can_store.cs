using Avalonia.Controls;
using Avalonia.Input;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>What the application is told of what a person has changed in the window, before they accept it, and how it has them go on with that later.</summary>
public class The_draft_that_an_application_can_store
{
   static readonly string Markdown = $"before\n\n{ADiagram.Markdown}\n\nafter";
   static readonly int Position = Markdown.IndexOf("```", StringComparison.Ordinal);
   static readonly DiagramDraft Changed = new(Guid.NewGuid(), Position, ADiagram.Description, $"{ADiagram.Description}x");

   readonly EditorWithADiagram _editor = new($"‸{Markdown}", ADiagram.Description);
   int _changes;

   public The_draft_that_an_application_can_store() => Editor.DiagramDraftsChanged += (_, _) => _changes++;

   MarkdownEditor Editor => _editor.InAWindow.Editor;

   ///<summary>All that is in them except <see cref="DiagramDraft.Id"/>, which is another each time that a person begins to edit a diagram.</summary>
   string Drafts => Describe([..Editor.DiagramDrafts]);
   static string Describe(params DiagramDraft[] drafts) => string.Join('\n', drafts.Select(it => it with { Id = Guid.Empty }));

   public class while_a_person_edits : The_draft_that_an_application_can_store
   {
      readonly DiagramWindowAsSeen _window;
      public while_a_person_edits() => _window = _editor.ClickEdit();

      [XFOnUIThread] public void there_is_none_before_they_have_changed_anything() => (Drafts, _changes).Must().Be(("", 0));

      public class and_has_changed_the_source : while_a_person_edits
      {
         public and_has_changed_the_source() => _window.TypeAtTheEnd("x");

         [XFOnUIThread] public void it_has_what_they_have_changed_it_into() => (Drafts, _changes).Must().Be((Describe(Changed), 1));

         [XFOnUIThread] public void it_follows_each_change()
         {
            _window.Type("yz");
            (Drafts, _changes).Must().Be((Describe(Changed with { Source = $"{ADiagram.Description}xyz" }), 3));
         }

         [XFOnUIThread] public void it_has_the_same_id_after_each_change()
         {
            var before = Editor.DiagramDrafts.Single();
            _window.Type("y");
            Editor.DiagramDrafts.Single().Must().Be(before with { Source = $"{before.Source}y" });
         }

         [XFOnUIThread] public void it_is_gone_once_the_source_is_as_it_was()
         {
            _window.Press(PhysicalKey.Backspace);
            (Drafts, _changes).Must().Be(("", 2));
         }

         [XFOnUIThread] public void it_is_gone_once_they_accept_it()
         {
            _window.Click("OK");
            (Drafts, _changes).Must().Be(("", 2));
         }

         [XFOnUIThread] public void it_is_gone_once_they_discard_it()
         {
            _window.Click("Cancel").Click("Discard");
            (Drafts, _changes).Must().Be(("", 2));
         }

         [XFOnUIThread] public void it_is_still_there_while_they_are_asked_whether_to_discard_it() => (_window.Click("Cancel"), Drafts).Must().Satisfy(it => it.Drafts == Describe(Changed));

         [XFOnUIThread] public void it_says_where_the_diagram_is_once_the_text_before_that_has_changed()
         {
            Editor.Document.Insert(0, "long ");
            Drafts.Must().Be(Describe(Changed with { Position = Position + 5 }));
         }

         [XFOnUIThread] public void it_says_no_place_once_all_of_the_text_is_replaced()
         {
            Editor.Document.Text = "after";
            Drafts.Must().Be(Describe(Changed with { Position = null }));
         }

         [XFOnUIThread] public void it_is_none_of_another_document()
         {
            Editor.Document = new TextDocument(Markdown);
            Drafts.Must().Be("");
         }

         public class and_the_application_ends : and_has_changed_the_source
         {
            public and_the_application_ends()
            {
               ((Window)TopLevel.GetTopLevel(Editor)!).Close(); // Not as by its button, which a person can't click while the dialog is open.
               _changes = 0;
            }

            [XFOnUIThread] public void it_is_still_there_to_be_stored() => (_editor.IsOpen, Drafts, _changes, Editor.Document.Text).Must().Be((false, Describe(Changed), 0, Markdown));
         }
      }
   }

   public class going_on_with_it_later : The_draft_that_an_application_can_store
   {
      DiagramWindowAsSeen Window => _editor.Opened!;

      bool GoOnWith(DiagramDraft draft)
      {
         var isOpened = Editor.EditDiagram(draft);
         HeadlessWindow.DoWhatIsPending();
         return isOpened;
      }

      [XFOnUIThread] public void opens_the_window_as_it_was() => (GoOnWith(Changed), Window.Source, Drafts).Must().Be((true, Changed.Source, Describe(Changed)));

      [XFOnUIThread] public void leaves_it_its_id()
      {
         GoOnWith(Changed);
         Editor.DiagramDrafts.Must().SequenceEqual([Changed]);
      }

      [XFOnUIThread] public void has_the_person_accept_it_as_any_change()
      {
         GoOnWith(Changed);
         Window.Click("OK");
         (Editor.Document.Text, Drafts).Must().Be((Markdown.Replace(ADiagram.Description, Changed.Source, StringComparison.Ordinal), ""));
      }

      [XFOnUIThread] public void asks_before_it_is_discarded()
      {
         GoOnWith(Changed);
         Window.Click("Cancel").Says.Must().Be("Discard your changes?");
      }

      [XFOnUIThread] public void lets_the_person_undo_it()
      {
         GoOnWith(Changed);
         Window.Press(PhysicalKey.Z, RawInputModifiers.Control).Source.Must().Be(ADiagram.Description);
      }

      [XFOnUIThread] public void finds_the_diagram_when_it_is_elsewhere_by_now()
      {
         Editor.Document.Insert(0, "long ");
         (GoOnWith(Changed), Window.Source).Must().Be((true, Changed.Source));
      }

      [XFOnUIThread] public void takes_the_one_at_its_place_when_several_are_alike()
      {
         Editor.Document.Text = $"{ADiagram.Markdown}\n\n{ADiagram.Markdown}";
         var second = Editor.Document.Text.LastIndexOf(ADiagram.Markdown, StringComparison.Ordinal);
         GoOnWith(Changed with { Position = second });
         Window.Click("OK");
         Editor.Document.Text.Must().Be($"{ADiagram.Markdown}\n\n{ADiagram.InMarkdown(Changed.Source)}");
      }

      [XFOnUIThread] public void opens_nothing_when_several_are_alike_and_none_is_at_its_place()
      {
         Editor.Document.Text = $"{ADiagram.Markdown}\n\n{ADiagram.Markdown}";
         (GoOnWith(Changed with { Position = 5 }), _editor.IsOpen).Must().Be((false, false));
      }

      [XFOnUIThread] public void opens_nothing_when_the_diagram_is_another_by_now()
      {
         Editor.Document.Text = ADiagram.MarkdownOfAWideOne;
         (GoOnWith(Changed), _editor.IsOpen).Must().Be((false, false));
      }

      [XFOnUIThread] public void opens_nothing_before_the_editor_is_in_a_window() => new MarkdownEditor { Document = new TextDocument(Markdown) }.EditDiagram(Changed).Must().BeFalse();

      [XFOnUIThread] public void works_while_the_source_view_is_shown()
      {
         Editor.ShowsSource = true;
         (GoOnWith(Changed), Window.Source).Must().Be((true, Changed.Source));
      }
   }

   ///<summary>As when an IDE destroys the window that it's in front of, while the tab of the editor stays.</summary>
   public class of_a_window_that_somebody_else_has_closed : The_draft_that_an_application_can_store
   {
      Window? _shown;

      public of_a_window_that_somebody_else_has_closed()
      {
         var other = new HeadlessWindow(new Panel());
         Editor.ShowDiagramWindow = window => other.ShowOwned(_shown = window);
         _editor.InAWindow.Window.Click(_editor.Link.Center);
         new DiagramWindowAsSeen(other.OwnedWindows[0]).TypeAtTheEnd("x");
         other.Close();
         Editor.ShowDiagramWindow = null;
      }

      [XFOnUIThread] public void is_what_the_person_goes_on_with_as_they_edit_the_diagram_again()
      {
         var closed = (_shown!.IsVisible, Drafts);
         (closed, _editor.ClickEdit().Source, Drafts).Must().Be(((false, Describe(Changed)), Changed.Source, Describe(Changed)));
      }

      [XFOnUIThread] public void is_gone_once_the_application_has_them_go_on_with_it_and_they_accept_it()
      {
         Editor.EditDiagram(Editor.DiagramDrafts.Single());
         HeadlessWindow.DoWhatIsPending();
         _editor.Opened!.Click("OK");
         (Editor.Document.Text, Drafts).Must().Be((Markdown.Replace(ADiagram.Description, Changed.Source, StringComparison.Ordinal), ""));
      }

      [XFOnUIThread] public void is_of_the_same_diagram_when_there_are_others_alike_before_it_by_now()
      {
         var stored = Editor.DiagramDrafts.Single();
         Editor.Document.Insert(0, $"{ADiagram.Markdown}\n\n");
         Editor.EditDiagram(stored);
         HeadlessWindow.DoWhatIsPending();
         _editor.Opened!.Click("OK");
         Editor.Document.Text.Must().Be($"{ADiagram.Markdown}\n\n{Markdown.Replace(ADiagram.Description, Changed.Source, StringComparison.Ordinal)}");
      }
   }
}
