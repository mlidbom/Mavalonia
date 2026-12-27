using Avalonia;
using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts;

///<summary>Where the box of a task that a person edits is drawn, before the text of the task.</summary>
class BoxLayout
{
   readonly DrawnBox _box;
   readonly double _baseline;

   internal BoxLayout(TaskParagraph task, DrawnBox box, Rect bounds, double baseline)
   {
      Task = task;
      _box = box;
      Bounds = bounds;
      _baseline = baseline;
   }

   internal TaskParagraph Task { get; }

   ///<summary>All that is before the first line of the text, and as high as that. It's easier to click than the box alone.</summary>
   internal Rect Bounds { get; }

   internal void Draw(DrawingContext context) => _box.Draw(context, new Point(Bounds.Left, _baseline - _box.Baseline));
}
