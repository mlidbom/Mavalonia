using Avalonia;
using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>A version, below its name when it has one.</summary>
sealed class NamedVersion : DockPanel
{
   const double NameFontSize = 12;

   readonly TextBlock? _name;

   ///<summary>How wide it has to be for all of its name, as it was measured last.</summary>
   double _nameWidth;

   ///<param name="version">Shows the version.</param>
   ///<param name="name">What a person reads above it. Null for nothing.</param>
   internal NamedVersion(VersionView version, string? name)
   {
      if(name is not null) Children.Add(_name = new TextBlock { Text = name, FontSize = NameFontSize, Opacity = 0.7, Margin = new Thickness(12, 6, 12, 2), [DockProperty] = Dock.Top });
      Children.Add(Version = version);
   }

   internal VersionView Version { get; }

   ///<summary>How wide it has to be for all of its name, and for the lines that count: see <see cref="VersionView.NeededWidth"/>.</summary>
   internal double NeededWidth => Math.Max(_nameWidth, Version.NeededWidth);

   protected override Size MeasureOverride(Size availableSize)
   {
      MeasureName();
      return base.MeasureOverride(availableSize);
   }

   void MeasureName()
   {
      if(_name is null) return;

      _name.Measure(Size.Infinity);
      _nameWidth = _name.DesiredSize.Width;
   }
}
