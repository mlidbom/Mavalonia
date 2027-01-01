using Avalonia;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Specifications;

namespace Mavalonia.Markdown.Controls.Specifications.Going_from_reading_to_writing;

///<summary>The same markdown in a <see cref="MarkdownView"/> that a person reads, and in a <see cref="MarkdownEditor"/> that is as wide, which the application puts in its place for them to write in.</summary>
class BothControls
{
   static readonly Size SizeOfAWindow = new(300, 400);

   ///<summary>Two clicks that are nearer to one another than this are a double click, which selects a word.</summary>
   const double DistanceBetweenClicks = 7;

   const double DistanceBetweenRowsOfClicks = 9;

   readonly string _markdown;
   readonly ViewInAWindow _reading;
   readonly EditorInAWindow _writing;
   readonly double _topOfTheTextInTheEditor;

   ///<param name="markdown">What both show.</param>
   ///<param name="prepare">Sets properties that both controls have, such as what draws their links.</param>
   internal BothControls(string markdown, Action<MarkdownView, MarkdownEditor>? prepare = null)
   {
      _markdown = markdown;
      _reading = new ViewInAWindow(markdown);
      _writing = new EditorInAWindow(new TextDocument(markdown));
      prepare?.Invoke(_reading.View, _writing.Editor);
      foreach(var window in (HeadlessWindow[])[_reading.Window, _writing.Window])
      {
         window.Size = SizeOfAWindow;
         window.RenderFrame();
      }
      _writing.Editor.Selection = TextSelection.CaretAt(0);
      _topOfTheTextInTheEditor = _writing.RenderedView.CaretRectangle.Top;
   }

   ///<summary>Renders frames of both until <paramref name="isShown"/> of each, such as until an image is loaded.</summary>
   internal BothControls Until(Func<ViewInAWindow, bool> isShown, Func<EditorInAWindow, bool> isShownToo)
   {
      _reading.Window.RenderFramesUntil(() => isShown(_reading));
      _writing.Window.RenderFramesUntil(() => isShownToo(_writing));
      return this;
   }

   ///<summary>Clicks all over the text, and beside it and below it.</summary>
   ///<returns>Each place at which <see cref="MarkdownView.GetOffsetAt"/> returns another offset than the caret of the editor is at after a click there.</returns>
   internal IReadOnlyList<Difference> Differences => [..PlacesToClick.Select(ClickAt).Where(it => it.InTheView != it.InTheEditor)];

   IEnumerable<Point> PlacesToClick
   {
      get
      {
         for(var y = 1.0; y < _reading.View.DesiredSize.Height + 30; y += DistanceBetweenRowsOfClicks)
            for(var x = 1.0; x < SizeOfAWindow.Width; x += DistanceBetweenClicks)
               if(_writing.RenderedView.TaskWhoseBoxIsAt(InTheEditor(new Point(x, y))) is null)
                  yield return new Point(x, y);
      }
   }

   Difference ClickAt(Point point)
   {
      _writing.Window.Click(_writing.Window.PointOf(_writing.RenderedView, InTheEditor(point)));
      return new Difference(point, InTheView: Described(_reading.View.GetOffsetAt(point)), InTheEditor: _writing.Markdown);
   }

   ///<summary>The same place in the editor, where code that the text starts with is further up: a view has room above it for its buttons.</summary>
   Point InTheEditor(Point inTheView) => new(inTheView.X, Math.Max(1, inTheView.Y + _topOfTheTextInTheEditor - _reading.View.CaretRectangle.Top));

   string Described(int offset) => new MarkdownWithSelection(_markdown, TextSelection.CaretAt(offset)).ToString();

   ///<param name="At">Where in the view the click is.</param>
   ///<param name="InTheView">Where <see cref="MarkdownView.GetOffsetAt"/> puts the caret.</param>
   ///<param name="InTheEditor">Where the click puts it in the editor.</param>
   internal record Difference(Point At, string InTheView, string InTheEditor);
}
