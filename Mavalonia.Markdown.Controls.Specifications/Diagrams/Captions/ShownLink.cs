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

   ///<summary>Those that <paramref name="view"/>, whose markdown has no links, shows now, from left to right.</summary>
   internal static IReadOnlyList<ShownLink> In(ViewInAWindow view) =>
      [..FromLeftToRight(new LinkFinder(new Rect(view.View.Bounds.Size), view.View.TargetOfTheLinkAt).Find()).Select(it => it with { Bounds = InTheWindow(view, it.Bounds) })];

   ///<summary>Those that the rendered view of <paramref name="editor"/>, whose markdown has no links, shows while the pointer is in <paramref name="area"/>, from left to right: a click on each, with Ctrl, tells where it leads.</summary>
   internal static IReadOnlyList<ShownLink> In(EditorInAWindow editor, Rect area)
   {
      return FromLeftToRight(new LinkFinder(area, TargetAt).Find());

      string? TargetAt(Point point)
      {
         if(!IsOnALink(point)) return null;

         editor.LinkClicks.Clear();
         editor.Window.Click(point, RawInputModifiers.Control);
         return editor.ClickedLinks.Single();
      }

      bool IsOnALink(Point point) => CanBeClicked(editor, point, RawInputModifiers.Control) && !CanBeClicked(editor, point, RawInputModifiers.None);
   }

   ///<summary>
   /// Where in <paramref name="area"/> the links are that open a window for the diagram there, the one that it's edited in and then the one that it's read in: the only things that the pointer shows can be clicked without Ctrl.<br/>
   /// Empty when none are there.
   ///</summary>
   internal static IReadOnlyList<Rect> ToWindows(EditorInAWindow editor, Rect area) =>
      [..new LinkFinder(area, point => CanBeClicked(editor, point, RawInputModifiers.None) ? "a window" : null).Find().Select(it => it.Bounds).OrderBy(it => it.Left)];

   static bool CanBeClicked(EditorInAWindow editor, Point point, RawInputModifiers modifiers)
   {
      editor.Window.MoveThePointerTo(point, modifiers);
      return editor.RenderedView.Cursor?.ToString() == nameof(StandardCursorType.Hand);
   }

   ///<summary>Each target once, also when the link to it is on several lines.</summary>
   static IReadOnlyList<ShownLink> FromLeftToRight(IReadOnlyList<ShownLink> links) =>
      [..links.GroupBy(it => it.Target, it => it.Bounds)
              .Select(it => new ShownLink(it.Key, it.Aggregate((bounds, others) => bounds.Union(others))))
              .OrderBy(it => it.Bounds.Left)];

   static Rect InTheWindow(ViewInAWindow view, Rect boundsInTheView) => new(view.Window.PointOf(view.View, boundsInTheView.TopLeft), boundsInTheView.Size);
}
