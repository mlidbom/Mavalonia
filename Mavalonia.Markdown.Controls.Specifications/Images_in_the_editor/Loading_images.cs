using Avalonia.Input;
using Avalonia.Media;
using AvaloniaEdit.Document;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>The application decides which images are loaded. The markup of the others is shown.</summary>
public class Loading_images
{
   [XFOnUIThread] public void is_not_done_unless_the_application_does_it() => new EditorInAWindow("a ![b](c.png)‸").Shown.Must().Be("a ![b](c.png)");
   [XFOnUIThread] public void asks_for_each_address_once() => new EditorWithImages("![a](b.png) ![c](b.png) ![d](missing.png) ![e](missing.png)‸").Type("x").AskedFor.Must().SequenceEqual(["b.png", "missing.png"]);
   [XFOnUIThread] public void shows_each_that_there_is_in_place_of_its_markup() => new EditorWithImages("a ![b](c.png)\n\n- ![d][e]\n\n| ![f](missing.png) |\n|---|\n\n[e]: g.png‸").Shown.Must().Be("a ▣\n▣\n![f](missing.png)\n[e]: g.png");

   [XFOnUIThread] public void is_done_as_a_document_is_opened_with_the_caret_at_its_end_in_the_definition_of_an_address()
   {
      var asked = new List<string>();
      var editor = new EditorInAWindow(new TextDocument("![a][b]\n\n[b]: c.png"));
      editor.Editor.LoadImage = source =>
      {
         asked.Add(source);
         return EditorWithImages.LoadUnlessMissing(source);
      };
      editor.Window.RenderFrame();
      asked.Must().SequenceEqual(["c.png"]);
   }

   [XFOnUIThread] public void shows_none_in_code() => new EditorWithImages("`![a](b.png)`‸").Shown.Must().Be("![a](b.png)");

   public class of_which_one_is_loaded_late : Loading_images
   {
      readonly TaskCompletionSource<IImage?> _loading = new();
      readonly EditorWithImages _editor;

      public of_which_one_is_loaded_late() => _editor = new EditorWithImages("a ![b](c.png) d‸", load: _ => _loading.Task);

      EditorWithImages Loaded => _editor.After(() => _loading.SetResult(new PictureInOneColour(Brushes.Orange) { Size = new(10, 10) }));

      [XFOnUIThread] public void shows_its_markup_until_then() => _editor.Shown.Must().Be("a ![b](c.png) d");
      [XFOnUIThread] public void shows_it_then() => Loaded.Shown.Must().Be("a ▣ d");
      [XFOnUIThread] public void leaves_the_caret_where_it_was() => Loaded.Type("e").Markdown.Must().Be("a ![b](c.png) de‸");
      [XFOnUIThread] public void does_not_break_off_what_one_undo_undoes()
      {
         _editor.Type("e");
         Loaded.Type("f").Press(PhysicalKey.Z, RawInputModifiers.Control).Markdown.Must().Be("a ![b](c.png) d‸");
      }

      [XFOnUIThread] public void shows_its_markup_for_as_long_as_the_caret_is_in_it()
      {
         _editor.Press(PhysicalKey.ArrowLeft, times: 4);
         Loaded.Shown.Must().Be("a ![b](c.png) d");
      }

      [XFOnUIThread] public void shows_none_when_the_application_loads_none_any_more_by_then()
      {
         _editor.Editor.LoadImage = null;
         Loaded.Shown.Must().Be("a ![b](c.png) d");
      }
   }

   public class otherwise_than_before : Loading_images
   {
      readonly EditorWithImages _editor = new("a ![b](c.png)‸");

      [XFOnUIThread] public void shows_the_markup_when_none_are_loaded_any_more() => _editor.After(() => _editor.Editor.LoadImage = null).Shown.Must().Be("a ![b](c.png)");
      [XFOnUIThread] public void shows_what_is_loaded_now() => _editor.After(() => _editor.Editor.LoadImage = _ => Task.FromResult<IImage?>(new PictureInOneColour(Brushes.Orange) { Size = new(200, 10) })).BoundsOf("![b](c.png)").Width.Must().Be(200.0);
   }

   [XFOnUIThread] public void shows_at_once_an_image_of_another_document_that_is_loaded_already()
   {
      var editor = new EditorWithImages("![b](c.png)‸");
      editor.Editor.Document = new TextDocument("a ![d](c.png)");
      editor.Shown.Must().Be("a ▣");
   }

   public class while_the_source_is_shown : Loading_images
   {
      readonly EditorWithImages _editor = new("a‸");

      public while_the_source_is_shown() => _editor.After(() => _editor.Editor.ShowsSource = true).After(() => _editor.Editor.Document.Text = "a ![b](c.png) d");

      [XFOnUIThread] public void asks_for_none() => _editor.AskedFor.Must().BeEmpty();

      public class until_the_rendered_view_is_with_the_caret_in_the_markup : while_the_source_is_shown
      {
         public until_the_rendered_view_is_with_the_caret_in_the_markup()
         {
            _editor.Editor.Selection = TextSelection.CaretAt(9);
            _editor.After(() => _editor.Editor.ShowsSource = false);
         }

         [XFOnUIThread] public void asks_for_it() => _editor.AskedFor.Must().SequenceEqual(["c.png"]);

         public class a_second_time : until_the_rendered_view_is_with_the_caret_in_the_markup
         {
            public a_second_time()
            {
               _editor.After(() => _editor.Editor.ShowsSource = true);
               _editor.Editor.Selection = TextSelection.CaretAt(9);
               _editor.After(() => _editor.Editor.ShowsSource = false);
            }

            [XFOnUIThread] public void shows_the_image() => _editor.Shown.Must().Be("a ▣ d");
            [XFOnUIThread] public void puts_the_caret_beside_the_image() => _editor.Markdown.Must().Be("a ‸![b](c.png) d");
         }
      }
   }

   ///<summary>As <see cref="MarkdownEditor.EffectiveDialect"/> promises, though what is shown depends on what is loaded and on where the caret is.</summary>
   public class has_an_application_read_the_same_text_as_the_editor_shows : Loading_images
   {
      static void IsReadAsShownIn(EditorWithImages editor, string shown) => new { editor.Shown, editor.ReadByTheApplication }.Must().Be(new { Shown = shown, ReadByTheApplication = shown });

      [XFOnUIThread] public void of_images_that_are_shown() => IsReadAsShownIn(new EditorWithImages("a ![b](c.png) d‸"), "a ▣ d");
      [XFOnUIThread] public void of_images_that_there_are_not() => IsReadAsShownIn(new EditorWithImages("a ![b](missing.png) d‸"), "a ![b](missing.png) d");
      [XFOnUIThread] public void with_the_caret_in_the_markup_of_one() => IsReadAsShownIn(new EditorWithImages("![a](c.png) ![b](c.pn‸)").Type("g"), "▣ ![b](c.png)");
      [XFOnUIThread] public void with_the_caret_gone_from_the_markup_of_one() => IsReadAsShownIn(new EditorWithImages("![a](c.png) ![b](c.pn‸)").Type("g").Press(PhysicalKey.Home), "▣ ▣");
   }
}
