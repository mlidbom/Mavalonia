using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Ticks the box of a task, or takes the tick away.</summary>
class TogglingATask
{
   const int LengthOfTheBox = 3;

   readonly TaskParagraph _task;

   internal TogglingATask(TaskParagraph task) => _task = task;

   ///<summary>All that is before the text is written anew, rather than the char in the box alone, so that the caret is before the text once that is undone.</summary>
   internal SourceChange Change(RenderedMarkdown rendered) =>
      SourceChange.Replace(rendered, _task.Marks, (_task.IsTicked ? "[ ]" : "[x]") + rendered.Source[(_task.Marks.Start + LengthOfTheBox).._task.Marks.End]);
}
