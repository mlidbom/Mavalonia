using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using static Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code.EditorThatAsksForALanguage;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

public class Languages_that_people_have_added
{
   readonly EditorThatAsksForALanguage _editor = AfterAFence(added: ["zig", "Nim"]);

   [XFOnUIThread] public void are_among_the_others_by_name() => _editor.Listed.Where(it => it is "Mermaid" or "SQL" or "Makefile" or "Nim" or "Objective-C" or "XSL" or "zig").Must().SequenceEqual(["Mermaid", "SQL", "Makefile", "Nim", "Objective-C", "XSL", "zig"]);
   [XFOnUIThread] public void are_found_as_the_others_are() => _editor.Type("im").Seen.Must().Be(new LanguageBoxAsSeen("im", Selected: "Nim"));
   [XFOnUIThread] public void are_written_as_they_were_added() => _editor.Type("nim").PressEnter().Markdown.Must().Be("```Nim\n‸\n```");
   [XFOnUIThread] public void are_the_only_ones_that_can_be_removed() => (_editor.RemovalOf("zig") is not null, _editor.RemovalOf("Nim") is not null, _editor.RemovalOf("Ruby") is not null).Must().Be((true, true, false));

   [XFOnUIThread] public void are_gone_from_the_list_and_from_the_application_when_they_are_removed()
   {
      _editor.RemoveFromTheList("zig");
      _editor.Editor.AddedCodeLanguages.Must().SequenceEqual(["Nim"]);
      _editor.Must().Satisfy(it => it.IsAsking && it.TextBox.IsFocused && !it.Listed.Contains("zig") && it.Listed.Contains("Nim"));
   }

   [XFOnUIThread] public void are_gone_from_what_is_found_when_they_are_removed() => _editor.Type("zig").RemoveFromTheList("zig").Seen.Must().Be(new LanguageBoxAsSeen("zig"));

   [XFOnUIThread] public void leave_the_list_scrolled_to_where_it_is_when_one_is_removed()
   {
      _editor.RemovalOf("Nim"); // Scrolls to it.
      var before = _editor.List.Scroll!.Offset;
      _editor.RemoveFromTheList("Nim");
      (_editor.List.Scroll!.Offset, before.Y > 100).Must().Be((before, true));
   }

   [XFOnUIThread] public void are_not_there_twice_when_the_list_has_them_by_now() => AfterAFence(added: ["rust", "CS"]).Listed.Count.Must().Be(64);

   ///<summary>As the documentation says that an application saves them.</summary>
   [XFOnUIThread] public void are_those_of_the_application_when_a_style_of_it_gives_all_editors_its_own()
   {
      var saved = new List<string>();
      var languages = new ObservableCollection<string>(["zig"]);
      languages.CollectionChanged += (_, _) => saved = [..languages];
      var (one, another) = (new MarkdownEditor(), new EditorOfTheApplication());
      var window = new HeadlessWindow(new StackPanel
      {
         Children = { one, another },
         Styles = { new Style(it => it.Is<MarkdownEditor>()) { Setters = { new Setter(MarkdownEditor.AddedCodeLanguagesProperty, languages) } } }
      });
      one.FocusTheView();
      window.Type("```nim");
      window.Press(PhysicalKey.Enter, times: 2);
      saved.Must().SequenceEqual(["zig", "nim"]);
      another.AddedCodeLanguages.Must().SequenceEqual(["zig", "nim"]);
   }

   sealed class EditorOfTheApplication : MarkdownEditor;

   public class in_an_application_that_does_nothing_about_them : Languages_that_people_have_added
   {
      readonly MarkdownEditor _one = new();
      readonly MarkdownEditor _another = new();

      [XFOnUIThread] public void are_those_of_all_its_editors() => ReferenceEquals(_one.AddedCodeLanguages, _another.AddedCodeLanguages).Must().BeTrue();

      [XFOnUIThread] public void are_there_again_when_a_binding_gives_null()
      {
         _one.AddedCodeLanguages = null!;
         ReferenceEquals(_one.AddedCodeLanguages, _another.AddedCodeLanguages).Must().BeTrue();
      }
   }
}
