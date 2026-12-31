using System.Text.RegularExpressions;
using Jint.Runtime;
using Mavalonia.Markdown.SystemBX;

namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>Draws the diagrams that are described in <see href="https://mermaid.js.org">Mermaid</see> as SVG, by Mermaid itself.</summary>
///<remarks>
/// Mermaid is loaded with the first diagram, which takes most of a second and 30 MB of memory, and more of it with others: 50 MB with the types that are most common.<br/>
/// It draws one at a time, on a <see cref="DeepStackThread"/>, as a diagram may take seconds, and have thousands of parts inside one another.
///</remarks>
sealed class MermaidRenderer
{
   ///<summary>In pixels, wide or high. As many messages as a description has room for are 179,000 high, but one can also say that its text is a million pixels high.</summary>
   const double LargestSize = 200_000;

   readonly ITextMeasurer? _textMeasurer;

   ///<summary>Null before the first diagram, and after one that broke a limit.</summary>
   MermaidEngine? _engine;

   ///<param name="textMeasurer">Null to only find errors: the text needn't fit in its boxes then.</param>
   internal MermaidRenderer(ITextMeasurer? textMeasurer = null) => _textMeasurer = textMeasurer;

   ///<summary>Whether <paramref name="description"/> can be drawn, and so whether there's an error in it, is the same whatever the <paramref name="theme"/>.</summary>
   ///<remarks>Unpaired surrogates are replaced, as neither an SVG can have them, nor an error that an application stores or sends.</remarks>
   internal MermaidDrawing Draw(string description, DiagramTheme theme) => DrawValidText(description.ReplaceUnpairedSurrogates(), theme);

   MermaidDrawing DrawValidText(string description, DiagramTheme theme)
   {
      var engine = _engine ?? new MermaidEngine(_textMeasurer);
      _engine = null; // It's kept only if nothing is thrown.
      try
      {
         var drawing = RejectUnusable(engine.Draw(description, theme), description);
         _engine = engine;
         return drawing;
      }
      catch(Exception error) when(error is TimeoutException or RegexMatchTimeoutException)
      {
         return MermaidDrawing.NotDrawnFor(MermaidErrors.TooSlow(description));
      }
      catch(MemoryLimitExceededException)
      {
         return MermaidDrawing.NotDrawnFor(MermaidErrors.TooLarge(description));
      }
   }

   ///<summary>The <paramref name="drawing"/> itself, unless nothing is seen in it, or it's larger than <see cref="LargestSize"/>.</summary>
   static MermaidDrawing RejectUnusable(MermaidDrawing drawing, string description)
   {
      if(!drawing.IsDrawn) return drawing;

      return new MermaidSvg(drawing.Svg) switch
      {
         { HasShapes: false } => MermaidDrawing.NotDrawnFor(MermaidErrors.NothingToDraw(description)),
         { Width: <= LargestSize, Height: <= LargestSize } => drawing,
         _ => MermaidDrawing.NotDrawnFor(MermaidErrors.TooLarge(description))
      };
   }
}
