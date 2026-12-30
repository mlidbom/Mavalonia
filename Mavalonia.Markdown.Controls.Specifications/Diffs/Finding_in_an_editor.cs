using Avalonia;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Differences;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.The_find_bar;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

///<summary>With a <see cref="FindBar"/>, in a diff that is shown side by side.</summary>
public class Finding_in_an_editor
{
   static readonly string Diff = $"```diff\n-a shop\n+a shopper\n{string.Join('\n', Enumerable.Range(1, 60).Select(it => $" line {it}"))}\n+the shop\n```";

   readonly EditorWithAFindBar _editor = new($"‸my shop\n\n{Diff}\n\nyour shop");

   SideBySideDifferenceView ShownDiff => _editor.Editor.GetVisualDescendants().OfType<SideBySideDifferenceView>().Single();
   SidesOfADifference Sides => new(ShownDiff, _editor.Window);

   public Finding_in_an_editor()
   {
      _editor.Window.RenderFrame();
      _editor.Find("shop");
   }

   void GoOn(int times)
   {
      for(var time = 0; time < times; time++) _editor.ClickTheButton("Next match");
      _editor.Window.RenderFrame();
   }

   [XFOnUIThread] public void finds_each_place_in_it() => _editor.Says.Must().Be("1 of 5");

   [XFOnUIThread] public void highlights_each_on_the_sides_that_have_it()
   {
      (Highlighted(Sides.Before), Highlighted(Sides.After)).Must().Be((1, 2));

      int Highlighted(MarkdownView side) => side.Highlights.Count(it => ReferenceEquals(it.Background, _editor.FindBar.MatchBrush));
   }

   public class and_going_on_to_the_last_in_it : Finding_in_an_editor
   {
      public and_going_on_to_the_last_in_it() => GoOn(times: 3);

      [XFOnUIThread] public void says_which_it_is() => _editor.Says.Must().Be("4 of 5");

      [XFOnUIThread] public void selects_all_of_the_diff() => _editor.Markdown.Must().Contain("```diff\n⟦-a shop").Contain("+the shop⟧\n```");

      [XFOnUIThread] public void scrolls_the_diff_to_it() => new Rect(_editor.Window.PointOf(ShownDiff, default), ShownDiff.Bounds.Size).Must().Satisfy(it => it.Contains(Sides.InTheWindow(Sides.After, "the shop")));

      [XFOnUIThread] public void and_further_leaves_the_diff()
      {
         GoOn(times: 1);
         _editor.Markdown.Must().EndWith("your ⟦shop⟧");
      }

      [XFOnUIThread] public void and_back_goes_to_the_one_before()
      {
         _editor.ClickTheButton("Previous match");
         _editor.Says.Must().Be("3 of 5");
      }
   }
}
