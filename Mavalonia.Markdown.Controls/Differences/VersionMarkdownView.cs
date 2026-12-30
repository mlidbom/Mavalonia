namespace Mavalonia.Markdown.Controls.Differences;

///<summary>Shows the markdown of a version in a <see cref="VersionView"/>.</summary>
class VersionMarkdownView : MarkdownView
{
   ///<summary>To the application's styles it's a <see cref="MarkdownView"/>, as it is where the application gets it: see <see cref="SideBySideDifferenceView.Before"/>.</summary>
   protected override Type StyleKeyOverride => typeof(MarkdownView);

   ///<summary>Whether a line that is longer than the view is wide goes on below. Otherwise, it's scrolled sideways.</summary>
   internal virtual bool WrapsLines => true;

   ///<summary>The <see cref="LineBoundaries"/> are of each line of the code, also of a diff, and what is red or green was changed between the versions.</summary>
   private protected override bool RecognizesDiffs => false;
}
