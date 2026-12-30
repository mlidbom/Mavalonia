using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Differences;
using Mavalonia.Markdown.Controls.Differences.Scrolling;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Differences;

namespace Mavalonia.Markdown.Controls;

///<summary>
/// Shows how a markdown text differs from what it was before: both versions beside each other, as they're rendered, with what was removed in red and what was added in green.<br/>
/// Each change is connected with its place in the other version, and the two scroll together, so that lines that both have are level in the middle.
///</summary>
///<remarks>
/// When there is only one version, as of a new text, that has the whole width. <see cref="TextDifference"/> says the difference in the markdown itself.<br/>
/// A diff in either version, code in the language <c>diff</c>, is shown as any other code is, whatever the <see cref="RenderedMarkdownView.DiffLayout"/> of that is.
///</remarks>
public sealed class SideBySideDifferenceView : Decorator
{
   const double ConnectorsWidth = 44;
   const double NameFontSize = 12;

   ///<summary>Has the names in its first row, and the versions in the second.</summary>
   readonly Grid _grid = new() { RowDefinitions = new RowDefinitions("Auto,*") };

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
      Child = _grid;
      if(BeforeView is not null && AfterView is not null) AddBesideEachOther(BeforeView, AfterView, difference, names);
      else if(BeforeView is not null) Add(BeforeView, names?.Before, column: 0);
      else if(AfterView is not null) Add(AfterView, names?.After, column: 0);

      VersionView? CreateView(ComparedVersion version, VersionColors colors) => version.Version.Lines.Count > 0 ? new VersionView(version, colors, createView()) : null;
   }

   void AddBesideEachOther(VersionView before, VersionView after, MarkdownDifference difference, (string Before, string After)? names)
   {
      _grid.ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(ConnectorsWidth, GridUnitType.Pixel), new ColumnDefinition(GridLength.Star)];
      Add(before, names?.Before, column: 0);
      Add(after, names?.After, column: 2);
      _grid.Children.Add(new ChangeConnectors(before, after, difference) { [Grid.ColumnProperty] = 1, [Grid.RowProperty] = 1 });

      var scrolling = new SynchronizedScrolling(before, after, difference.Changes);
      AddHandler(PointerWheelChangedEvent, (_, wheel) => scrolling.TurnWheel(wheel), RoutingStrategies.Tunnel);
   }

   void Add(VersionView version, string? name, int column)
   {
      if(name is not null) _grid.Children.Add(new TextBlock { Text = name, FontSize = NameFontSize, Opacity = 0.7, Margin = new Thickness(12, 6, 12, 2), [Grid.ColumnProperty] = column });
      Grid.SetColumn(version, column);
      Grid.SetRow(version, 1);
      _grid.Children.Add(version);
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
   internal double WidthOfAllLines
   {
      get
      {
         var widthOfEach = Math.Max(Before?.DesiredSize.Width ?? 0, After?.DesiredSize.Width ?? 0);
         return Before is null || After is null ? widthOfEach : 2 * widthOfEach + ConnectorsWidth;
      }
   }
}
