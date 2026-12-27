using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>It's shown as one anywhere else is: also in the paragraph that has the box.</summary>
public class An_image_in_a_task
{
   readonly ViewWithLoadedImages _view = new();

   static string Shown(string markdown) => new EditorWithImages(markdown).Shown;
   string ShownAfter(string markdown, params Action<RenderedEditor>[] edits) => _view.ShownAfter(markdown, edits);

   [XFOnUIThread] public void is_shown_from_the_start() => Shown("- [ ] a ![b](c.png) d‸").Must().Be("a ▣ d");
   [XFOnUIThread] public void that_is_ticked_is_shown_from_the_start() => Shown("- [x] ![b](c.png)‸").Must().Be("▣");
   [XFOnUIThread] public void is_loaded() => new EditorWithImages("- [ ] a ![b](c.png) d‸").AskedFor.Must().SequenceEqual(["c.png"]);
   [XFOnUIThread] public void is_shown_once_its_line_is_made_a_task() => ShownAfter("a ![b c](i.png) d‸", it => it.ToggleTaskList()).Must().Be("a ▣ d");
   [XFOnUIThread] public void is_shown_once_its_task_is_made_a_line() => ShownAfter("- [ ] a ![b c](i.png) d‸", it => it.ToggleTaskList()).Must().Be("a ▣ d");
   [XFOnUIThread] public void is_shown_once_its_task_is_ticked() => ShownAfter("- [ ] a ![b c](i.png) d‸", it => it.ToggleTask((TaskParagraph)it.CaretPosition.Block)).Must().Be("a ▣ d");
   [XFOnUIThread] public void is_deleted_as_a_whole() => _view.After("- [ ] a![b c](i.png)‸d", it => it.DeleteCharacterBefore()).Must().Be("- [ ] a‸d");
}
