using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>What diagrams are drawn with, so that they look as what is around them does.</summary>
///<param name="Background">What is behind the diagram, which its own colours are mixed with. Nothing is seen through it.</param>
///<param name="Foreground">The colour of its text.</param>
///<param name="Accent">The colour of what stands out in it.</param>
///<param name="Font">The name of the font of its text.</param>
///<param name="MonospaceFont">The name of the font of the code in it, such as the members of a class.</param>
readonly record struct DiagramLooks(Color Background, Color Foreground, Color Accent, string Font, string MonospaceFont)
{
   static readonly Color DarkPage = Color.FromRgb(30, 30, 30);

   ///<summary>The background is as the box of code is on a page in the colours of the theme.</summary>
   internal static DiagramLooks Of(MarkdownAppearance appearance)
   {
      var page = appearance.IsDark ? DarkPage : Colors.White;
      var background = Over(page, appearance.CodeBackground, otherwise: page);
      return new DiagramLooks(background,
                              Foreground: Over(background, appearance.Foreground, otherwise: appearance.IsDark ? Colors.White : Colors.Black),
                              Accent: Over(background, appearance.LinkForeground, otherwise: Colors.RoyalBlue),
                              NameOf(appearance.FontFamily),
                              NameOf(appearance.MonospaceFontFamily));
   }

   ///<summary>The colour that <paramref name="brush"/> has when it's drawn over <paramref name="behind"/>, or <paramref name="otherwise"/> when it's of more than one colour.</summary>
   static Color Over(Color behind, IBrush brush, Color otherwise)
   {
      if(brush is not ISolidColorBrush { Color: var colour }) return otherwise;

      var opacity = brush.Opacity * colour.A / byte.MaxValue;
      return Color.FromRgb(Mixed(behind.R, colour.R), Mixed(behind.G, colour.G), Mixed(behind.B, colour.B));

      byte Mixed(byte below, byte above) => (byte)Math.Round(below + (above - below) * opacity);
   }

   ///<summary>The name of the font that text in <paramref name="family"/> is drawn with, which may list several, or be that of the system.</summary>
   static string NameOf(FontFamily family) => FontManager.Current.TryGetGlyphTypeface(new Typeface(family), out var font) ? font.FamilyName : family.Name;
}
