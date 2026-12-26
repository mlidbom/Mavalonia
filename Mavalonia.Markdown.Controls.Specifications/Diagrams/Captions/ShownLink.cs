using Avalonia;
using Avalonia.Input;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

///<summary>A link that a person sees in the caption of a diagram.</summary>
///<param name="Target">Where it leads.</param>
///<param name="Bounds">Where it is in the window, to a few pixels.</param>
readonly record struct ShownLink(string Target, Rect Bounds)
{
   internal const string OnReadingClassDiagrams = "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/uml-class-diagram-tutorial/";
   internal const string OnWritingClassDiagrams = "https://mermaid.js.org/syntax/classDiagram.html";

   const int Step = 3;

   ///<summary>Those that <paramref name="view"/>, whose markdown has no links, shows now, from left to right.</summary>
   internal static IReadOnlyList<ShownLink> In(ViewInAWindow view)
   {
      var points = from y in Steps(0, view.View.Bounds.Height)
                   from x in Steps(0, view.View.Bounds.Width)
                   let point = new Point(x, y)
                   let target = view.View.TargetOfTheLinkAt(point)
                   where target is not null
                   select (target, point: view.Window.PointOf(view.View, point));
      return [..points.GroupBy(it => it.target, it => it.point).Select(it => new ShownLink(it.Key, BoundsOf([..it]))).OrderBy(it => it.Bounds.Left)];
   }

   ///<summary>Those that the rendered view of <paramref name="editor"/>, whose markdown has no links, shows while the pointer is in <paramref name="area"/>, from left to right: a click on each, with Ctrl, tells where it leads.</summary>
   internal static IReadOnlyList<ShownLink> In(EditorInAWindow editor, Rect area)
   {
      var links = new List<ShownLink>();
      foreach(var y in Steps(area.Top, area.Bottom))
      {
         var alongTheLine = Steps(area.Left, area.Right).Select(x => new Point(x, y)).Where(IsOnALink).ToList();
         foreach(var point in alongTheLine.Where(point => !links.Any(it => it.Bounds.Contains(point))))
         {
            editor.LinkClicks.Clear();
            editor.Window.Click(point, RawInputModifiers.Control);
            var target = editor.ClickedLinks.Single();
            var already = links.FindIndex(it => it.Target == target);
            if(already < 0) links.Add(new ShownLink(target, BoundsOf([point])));
            else links[already] = new ShownLink(target, links[already].Bounds.Union(BoundsOf([point])));
         }
      }

      return [..links.OrderBy(it => it.Bounds.Left)];

      bool IsOnALink(Point point)
      {
         editor.Window.MoveThePointerTo(point, RawInputModifiers.Control);
         return editor.RenderedView.Cursor?.ToString() == nameof(StandardCursorType.Hand);
      }
   }

   static IEnumerable<double> Steps(double from, double to)
   {
      for(var at = from + 1; at < to; at += Step) yield return at;
   }

   static Rect BoundsOf(IReadOnlyList<Point> points) => new(new Point(points.Min(it => it.X), points.Min(it => it.Y)), new Point(points.Max(it => it.X), points.Max(it => it.Y)));
}
