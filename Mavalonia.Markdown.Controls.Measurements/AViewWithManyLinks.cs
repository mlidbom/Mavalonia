using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;

namespace Mavalonia.Markdown.Controls.Measurements;

///<summary>A window with one <see cref="MarkdownView"/> of a long document in it, scrolled to its middle.</summary>
class AViewWithManyLinks
{
   const double Height = 900;
   const double Width = 800;

   readonly Window _window;

   internal AViewWithManyLinks(string markdown)
   {
      View = new MarkdownView { Markdown = markdown };
      var scroll = new ScrollViewer { Content = View };
      _window = new Window { Width = Width, Height = Height, Content = scroll };
      _window.Show();
      MeasuredApplication.DoWhatIsPending();
      scroll.Offset = new Vector(0, (scroll.Extent.Height - Height) / 2);
      Draw();
   }

   internal MarkdownView View { get; }

   internal IReadOnlyList<TextLink> Links
   {
      set
      {
         View.Links = value;
         Draw();
      }
   }

   ///<summary>Draws the view anew, though nothing in it has changed.</summary>
   internal void DrawAnew()
   {
      View.InvalidateVisual();
      Draw();
   }

   void Draw()
   {
      MeasuredApplication.DoWhatIsPending();
      _window.CaptureRenderedFrame()?.Dispose();
   }

   ///<summary>Points spread over all of the window, each where the pointer could be moved to.</summary>
   internal static IEnumerable<Point> PointsAllOver() =>
      from row in Enumerable.Range(0, Rows)
      from column in Enumerable.Range(0, Columns)
      select new Point(Width * (column + 0.5) / Columns, Height * (row + 0.5) / Rows);

   const int Rows = 9;
   const int Columns = 11;

   internal void MoveThePointerTo(Point point)
   {
      _window.MouseMove(point);
      MeasuredApplication.DoWhatIsPending();
   }

   internal void Close() => _window.Close();
}
