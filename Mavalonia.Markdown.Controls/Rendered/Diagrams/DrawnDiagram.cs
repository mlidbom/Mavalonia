using System.Diagnostics.CodeAnalysis;
using Avalonia.Media;
using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>What comes of drawing a diagram: its <see cref="Image"/>, or else the <see cref="Error"/> in what describes it.</summary>
sealed class DrawnDiagram
{
   readonly Lazy<IImage>? _image;

   DrawnDiagram(Lazy<IImage>? image, DiagramError? error)
   {
      _image = image;
      Error = error;
   }

   ///<param name="makeTheImage">Done on the UI thread when the image is first shown, as Avalonia's objects belong to the thread that makes them. The diagram is drawn on another.</param>
   internal static DrawnDiagram As(Func<IImage> makeTheImage) => new(new Lazy<IImage>(makeTheImage), error: null);

   internal static DrawnDiagram NotDrawnFor(DiagramError error) => new(image: null, error);

   ///<summary>As large as its text is to be read where text has a font size of 14.</summary>
   internal IImage? Image => _image?.Value;

   internal DiagramError? Error { get; }

   [MemberNotNullWhen(true, nameof(Image))]
   [MemberNotNullWhen(false, nameof(Error))]
   internal bool IsDrawn => _image is not null;
}
