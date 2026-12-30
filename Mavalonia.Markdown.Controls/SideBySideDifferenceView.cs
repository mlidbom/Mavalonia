using Avalonia;
using Avalonia.Controls;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Differences.SideBySide;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls;

///<summary>
/// Shows how a markdown text differs from what it was before: both versions beside each other, as they're rendered, with what was removed in red and what was added in green.<br/>
/// Each change is connected with its place in the other version, and the two scroll together, so that lines that both have are level in the middle.<br/>
/// The former version has no more of the width than its lines and its name need, so that the two are close to each other. A person drags what is between them to divide it otherwise, and double-clicks that to have it as before.
///</summary>
///<remarks>
/// When there is only one version, as of a new text, that has the whole width. <see cref="TextDifference"/> says the difference in the markdown itself.<br/>
/// A diff in either version, code in the language <c>diff</c>, is shown as any other code is, whatever the <see cref="RenderedMarkdownView.DiffLayout"/> of that is.
///</remarks>
public sealed class SideBySideDifferenceView : Decorator
{
   ///<summary>Null when there is only one version.</summary>
   readonly VersionPair? _pair;

   ///<param name="before">The markdown of the text as it was. Empty when there was none.</param>
   ///<param name="after">The markdown of the text as it is. Empty when there is none any more.</param>
   ///<param name="nameBefore">What a person reads above the former version, such as <c>Before</c>.</param>
   ///<param name="nameAfter">What a person reads above the other version, such as <c>After</c>.</param>
   public SideBySideDifferenceView(string before, string after, string nameBefore, string nameAfter)
      : this(MarkdownDifference.From(before, after), () => new VersionMarkdownView { Padding = new Thickness(12, 6) }, (nameBefore, nameAfter)) {}

   ///<param name="difference">What to show.</param>
   ///<param name="createView">Creates the view of a version.</param>
   ///<param name="names">What a person reads above the versions. Null for nothing.</param>
   internal SideBySideDifferenceView(MarkdownDifference difference, Func<VersionMarkdownView> createView, (string Before, string After)? names = null)
   {
      BeforeView = CreateView(difference.Before, VersionColors.Before);
      AfterView = CreateView(difference.After, VersionColors.After);
      var (before, after) = (WithName(BeforeView, names?.Before), WithName(AfterView, names?.After));
      _pair = before is not null && after is not null ? new VersionPair(before, after, difference) : null;
      Child = _pair ?? (Control?)before ?? after;

      VersionView? CreateView(ComparedVersion version, VersionColors colors) => version.Version.Lines.Count > 0 ? new VersionView(version, colors, createView()) : null;
      static NamedVersion? WithName(VersionView? version, string? name) => version is null ? null : new NamedVersion(version, name);
   }

   ///<summary>Shows the former version, for the application to set how it looks and which keys it takes. Its <see cref="MarkdownView.Markdown"/> and <see cref="MarkdownView.Highlights"/> are set here. Null when the text is new.</summary>
   [PublicAPI]
   public MarkdownView? Before => BeforeView?.Markdown;

   ///<summary>Shows the other version: see <see cref="Before"/>. Null when the text is deleted.</summary>
   [PublicAPI]
   public MarkdownView? After => AfterView?.Markdown;

   internal VersionView? BeforeView { get; }

   internal VersionView? AfterView { get; }

   ///<summary>How wide it has to be for no line to need scrolling sideways. Only of a diff, whose lines never wrap, once it has been measured.</summary>
   internal double WidthOfAllLines => _pair?.WidthOfAllLines ?? (BeforeView ?? AfterView)?.WidthOfAllLines ?? 0;
}
