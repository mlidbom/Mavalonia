using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>An image is shown in place of its markup once a person has written it, and not while they do.</summary>
public class Writing_an_image
{
   const RawInputModifiers Ctrl = RawInputModifiers.Control;

   [XFOnUIThread] public void shows_it_as_its_last_character_is_typed() => new EditorWithImages("‸").Type("a ![b](c.png)").Shown.Must().Be("a ▣");
   [XFOnUIThread] public void leaves_the_caret_after_it() => new EditorWithImages("‸").Type("a ![b](c.png)d").Markdown.Must().Be("a ![b](c.png)d‸");
   [XFOnUIThread] public void asks_for_it_once() => new EditorWithImages("‸").Type("a ![b](c.png) d").AskedFor.Must().SequenceEqual(["c.png"]);

   public class in_the_middle_of_its_markup : Writing_an_image
   {
      readonly EditorWithImages _editor = new EditorWithImages("![b](‸)").Type("c.png");

      [XFOnUIThread] public void shows_the_markup() => _editor.Shown.Must().Be("![b](c.png)");
      [XFOnUIThread] public void asks_for_nothing() => _editor.AskedFor.Must().BeEmpty();

      public class and_then_leaving_it : in_the_middle_of_its_markup
      {
         public and_then_leaving_it() => _editor.Press(PhysicalKey.ArrowRight);

         [XFOnUIThread] public void shows_the_image() => _editor.Shown.Must().Be("▣");
         [XFOnUIThread] public void asks_for_the_whole_address_alone() => _editor.AskedFor.Must().SequenceEqual(["c.png"]);
         [XFOnUIThread] public void leaves_the_markdown_as_it_was_written() => _editor.Markdown.Must().Be("![b](c.png)‸");

         public class and_undoing_what_was_written : and_then_leaving_it
         {
            public and_undoing_what_was_written() => _editor.Press(PhysicalKey.Z, Ctrl);

            [XFOnUIThread] public void shows_the_markup_again() => _editor.Shown.Must().Be("![b]()");
            [XFOnUIThread] public void puts_the_caret_back_in_the_markup() => _editor.Markdown.Must().Be("![b](‸)");
         }
      }
   }

   public class in_a_task : Writing_an_image
   {
      readonly EditorWithImages _editor = new EditorWithImages("- [ ] ![b](‸)").Type("c.png");

      [XFOnUIThread] public void shows_the_markup() => _editor.Shown.Must().Be("![b](c.png)");
      [XFOnUIThread] public void shows_it_when_the_caret_leaves_it() => _editor.Press(PhysicalKey.ArrowRight).Shown.Must().Be("▣");
   }

   public class whose_address_is_that_of_one_that_is_shown : Writing_an_image
   {
      readonly EditorWithImages _editor = new EditorWithImages("![a](c.png) ![b](c.pn‸)").Type("g");

      [XFOnUIThread] public void goes_on_showing_the_markup() => _editor.Shown.Must().Be("▣ ![b](c.png)");
      [XFOnUIThread] public void escapes_nothing() => _editor.Markdown.Must().Be("![a](c.png) ![b](c.png‸)");
      [XFOnUIThread] public void shows_it_when_the_caret_leaves_it() => _editor.Press(PhysicalKey.Home).Shown.Must().Be("▣ ▣");
   }

   public class with_what_is_selected_reaching_out_of_its_markup : Writing_an_image
   {
      readonly EditorWithImages _editor = new EditorWithImages("a ![b](c.png‸) d").Press(PhysicalKey.ArrowRight, RawInputModifiers.Shift, times: 2);

      [XFOnUIThread] public void shows_the_markup() => _editor.Shown.Must().Be("a ![b](c.png) d");
      [XFOnUIThread] public void leaves_selected_what_was_selected() => _editor.Markdown.Must().Be("a ![b](c.png⟦) ⟧d");
   }

   public class by_making_an_image_of_a_link : Writing_an_image
   {
      [XFOnUIThread] public void shows_the_markup_until_the_caret_leaves_it() => new EditorWithImages("a ‸[b](c.png)").Type("!").Shown.Must().Be("a ![b](c.png)");
      [XFOnUIThread] public void shows_it_when_the_caret_leaves_it() => new EditorWithImages("a ‸[b](c.png)").Type("!").Press(PhysicalKey.Home).Shown.Must().Be("a ▣");
   }

   public class in_the_definition_of_its_address : Writing_an_image
   {
      readonly EditorWithImages _editor = new EditorWithImages("![a][b]\n\n[b]: ‸").Type("c.png");

      [XFOnUIThread] public void asks_for_nothing() => _editor.AskedFor.Must().BeEmpty();
      [XFOnUIThread] public void asks_for_the_whole_address_when_the_caret_leaves_it() => _editor.Press(PhysicalKey.Home, Ctrl).AskedFor.Must().SequenceEqual(["c.png"]);
   }
}
