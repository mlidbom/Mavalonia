using Avalonia.Controls;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Specifications.Differences;

namespace Mavalonia.Markdown.Controls.Specifications.Diffs;

///<summary>A <see cref="MarkdownEditor"/> with a diff, in which a person is writing.</summary>
class DiffInAnEditor : EditorInAWindow
{
   ///<param name="markdown">The document, with the caret in it.</param>
   internal DiffInAnEditor(string markdown) : base(markdown) => Window.RenderFrame();

   ///<summary>Each diff that is shown side by side.</summary>
   internal IReadOnlyList<SidesOfADifference> AllSides => [..Editor.GetVisualDescendants().OfType<SideBySideDifferenceView>().OrderBy(it => Window.PointOf(it, default).Y).Select(it => new SidesOfADifference(it, Window))];

   ///<summary>The one diff that is shown side by side.</summary>
   internal SidesOfADifference Sides => AllSides.Single();

   ///<summary>Sets the editor's <see cref="MarkdownEditor.DiffLayout"/>.</summary>
   internal DiffInAnEditor ShowDiffsAs(DiffLayout layout)
   {
      Editor.DiffLayout = layout;
      Window.RenderFrame();
      return this;
   }

   ///<summary>Clicks <paramref name="layout"/> in the switch at the diff that has <paramref name="line"/>, which is shown as it's written.</summary>
   internal DiffInAnEditor SwitchWhereItIsWritten(string line, string layout)
   {
      Window.MoveThePointerTo(BoundsOf(line)[0].Center);
      return ClickInTheSwitch(layout);
   }

   ///<summary>Clicks <paramref name="layout"/> in the switch at a diff that is shown as <paramref name="sides"/>.</summary>
   internal DiffInAnEditor Switch(SidesOfADifference sides, string layout)
   {
      Window.MoveThePointerTo(Window.PointOf(sides.After, new(20, 20)));
      return ClickInTheSwitch(layout);
   }

   DiffInAnEditor ClickInTheSwitch(string layout)
   {
      Window.RenderFrame();
      Window.ClickTheCenterOf(Window.Seen<Button>().Single(it => it.Content as string == layout));
      Window.RenderFrame();
      return this;
   }
}
