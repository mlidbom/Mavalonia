using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

partial class LinkedStretches
{
   ///<summary>How the chars of a link look: how they're underlined, and in what colour they're drawn.</summary>
   ///<param name="Underline">How they're underlined.</param>
   ///<param name="Foreground">The colour they're drawn in. Null for the colour of links, <see cref="MarkdownAppearance.LinkForeground"/>.</param>
   internal readonly record struct Looks(LinkUnderline Underline, IBrush? Foreground)
   {
      internal static Looks Of(TextLink link) => new(link.Underline, link.Foreground);
   }
}
