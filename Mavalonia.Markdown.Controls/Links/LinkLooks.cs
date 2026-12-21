using Avalonia.Media;
using Mavalonia.Markdown.Controls.Rendered;

namespace Mavalonia.Markdown.Controls.Links;

///<summary>How the chars of a link that the application shows look: how they're underlined, and in what colour they're drawn.</summary>
///<param name="Underline">How they're underlined.</param>
///<param name="Foreground">The colour they're drawn in. Null for the colour of links that the view has, <see cref="RenderedMarkdownView.EffectiveLinkForeground"/>.</param>
readonly record struct LinkLooks(LinkUnderline Underline, IBrush? Foreground)
{
   ///<summary>
   /// Dots as long as the line is thick, with gaps twice as long, at the thickness and place that the font gives a solid underline.<br/>
   /// So a dotted part of a name and a solid part beside it read as one underline. Gaps as long as the dots blur into a faint solid line at 100%,
   /// and longer dots read as dashes from 150% on.
   ///</summary>
   static readonly TextDecorationCollection DottedUnderline = [new TextDecoration { Location = TextDecorationLocation.Underline, StrokeDashArray = [1, 2] }];

   ///<summary>What <see cref="Underline"/> is drawn as.</summary>
   internal TextDecorationCollection DrawnUnderline => Underline switch
   {
      LinkUnderline.Solid => TextDecorations.Underline,
      LinkUnderline.Dotted => DottedUnderline,
      _ => throw new ArgumentOutOfRangeException(nameof(Underline), Underline, "No such underline.")
   };
}
