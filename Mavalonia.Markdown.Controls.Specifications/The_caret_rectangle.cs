using Avalonia;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications;

public class The_caret_rectangle
{
   static Rect Of(EditorInAWindow editor) => editor.Editor.CaretRectangle;

   [XFOnUIThread] public void is_where_the_caret_is_in_the_rendered_view() => Of(new EditorInAWindow("one\n\ntwo\n\n‸three")).BottomLeft.Must().Satisfy(it => Point.Distance(it, new Point(10, 10 + 2 * (17 + 14) + 17)) < 8);
   [XFOnUIThread] public void is_where_the_caret_is_in_the_source_view() => Of(new EditorInAWindow("one\n\ntwo\n\n‸three") { Editor = { ShowsSource = true } }).BottomLeft.Must().Satisfy(it => Point.Distance(it, new Point(10, 10 + 5 * 19)) < 8);
   [XFOnUIThread] public void is_from_the_corner_of_the_editor() => Of(new EditorInAWindow("one\n\ntwo\n\n‸three") { Editor = { Margin = new Thickness(100) } }).BottomLeft.Must().Satisfy(it => Point.Distance(it, new Point(10, 10 + 2 * (17 + 14) + 17)) < 8);
   [XFOnUIThread] public void follows_the_caret_that_is_scrolled_into_sight_in_the_rendered_view() => Of(TypedAtTheEndOfManyParagraphs(inTheSource: false)).Must().Satisfy(it => it is { Top: >= 0, Bottom: <= 100 });
   [XFOnUIThread] public void follows_the_caret_that_is_scrolled_into_sight_in_the_source_view() => Of(TypedAtTheEndOfManyParagraphs(inTheSource: true)).Must().Satisfy(it => it is { Top: >= 0, Bottom: <= 100 });

   ///<summary>An editor 100 high, of which the caret is at the end of many paragraphs, after typing there.</summary>
   static EditorInAWindow TypedAtTheEndOfManyParagraphs(bool inTheSource) =>
      new EditorInAWindow(string.Join("\n\n", Enumerable.Range(1, 30)) + "‸") { Editor = { Height = 100, ShowsSource = inTheSource } }.Type("x");
}
