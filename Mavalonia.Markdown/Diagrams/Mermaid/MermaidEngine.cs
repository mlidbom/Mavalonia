using Jint;
using Jint.Constraints;
using Jint.Native;
using Jint.Native.Object;

namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>Runs Mermaid in Jint, a JavaScript engine in .NET. Mermaid loads what it needs for a type of diagram with the first diagram of that type.</summary>
///<remarks>It throws when a diagram breaks one of the limits. It can't be used any more then, as Mermaid was stopped in the middle of something.</remarks>
#pragma warning disable CA1001 //review: Disposing Jint's engine only empties caches that nothing else has, so the garbage collector takes it as well without that.
sealed class MermaidEngine
#pragma warning restore CA1001
{
   internal static readonly TimeSpan MaxDrawingTime = TimeSpan.FromSeconds(5);

   ///<summary>As many characters as Mermaid takes by itself.</summary>
   const int MaxDescriptionLength = 50_000;

   ///<summary>Half of what Mermaid allows by itself, as it takes time to make an image of the SVG too, which <see cref="MaxDrawingTime"/> doesn't bound.</summary>
   const int MaxSvgLength = 2_000_000;

   ///<summary>How much one diagram may allocate, most of which is garbage at once. Usual ones allocate 2 to 10 MB.</summary>
   const long MaxAllocatedBytes = 1_500_000_000;

   const int MaxArrayLength = 10_000_000;

   readonly OperationDeadlineConstraint _deadline = new();
   readonly Engine _engine;
   readonly JsValue _draw;
   readonly object _settings;

   ///<param name="textMeasurer">Null for Mermaid to estimate how wide text is, which is enough to find errors.</param>
   internal MermaidEngine(ITextMeasurer? textMeasurer)
   {
      _engine = new Engine(options =>
      {
         options.EnableModules(new EmbeddedModules());
         options.DisableStringCompilation();
         options.LimitMemory(MaxAllocatedBytes);
         options.Constraint(_deadline);
         options.Constraints.StackOverflowGuard = true;
         options.Constraints.MaxArraySize = MaxArrayLength;
         options.Constraints.RegexTimeout = MaxDrawingTime;
      });
      _settings = new
      {
         fontFamily = DiagramFonts.Families,
         maxDescriptionLength = MaxDescriptionLength,
         maxSvgLength = MaxSvgLength,
         measurer = textMeasurer is null ? null : new MermaidTextMeasurer(textMeasurer).Functions
      };
      _draw = _engine.Modules.Import(EmbeddedModules.DrawDiagram).Get("draw");
   }

   ///<exception cref="TimeoutException">It takes longer than <see cref="MaxDrawingTime"/>.</exception>
   ///<exception cref="System.Text.RegularExpressions.RegexMatchTimeoutException">A regular expression alone takes that long.</exception>
   ///<exception cref="Jint.Runtime.MemoryLimitExceededException">It takes too much memory.</exception>
   internal MermaidDrawing Draw(string description, DiagramTheme theme)
   {
      var result = CallDraw(description, theme);
      return result.Get("error") is ObjectInstance error
                ? MermaidDrawing.NotDrawnFor(MermaidErrors.From(new JavaScriptError(error), description))
                : MermaidDrawing.Of(result.Get("svg").AsString());
   }

   ///<summary>Calls <c>draw</c> of <c>draw-diagram.js</c>, which returns an object that has either <c>svg</c>, or <c>error</c>.</summary>
   ObjectInstance CallDraw(string description, DiagramTheme theme)
   {
      _deadline.Begin(MaxDrawingTime);
      try
      {
         return _engine.Invoke(_draw, description, theme.GetMermaidName(), _settings).UnwrapIfPromise().AsObject();
      }
      finally
      {
         _deadline.End();
      }
   }
}
