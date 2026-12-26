using System.Diagnostics.CodeAnalysis;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>What comes of drawing a diagram: its <see cref="Image"/>, or else the <see cref="Error"/> in what describes it.</summary>
sealed class DrawnDiagram
{
   DrawnDiagram(IImage? image, string? error)
   {
      Image = image;
      Error = error;
   }

   internal static DrawnDiagram As(IImage image) => new(image, error: null);
   internal static DrawnDiagram NotDrawnFor(string error) => new(image: null, error);

   ///<summary>As large as its text is to be read where text has a font size of 14.</summary>
   internal IImage? Image { get; }

   ///<summary>Told to a person: where the error is, and what is wrong there.</summary>
   internal string? Error { get; }

   [MemberNotNullWhen(true, nameof(Image))]
   [MemberNotNullWhen(false, nameof(Error))]
   internal bool IsDrawn => Image is not null;
}
