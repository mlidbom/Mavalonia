namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>Why Mermaid can't draw a diagram, as Mermaid tells it, or in our own words where its own are for programmers.</summary>
static class MermaidErrors
{
   const string FirstLine = "The first line has to say the type, such as `flowchart LR`, `sequenceDiagram` or `classDiagram`.";
   const string HowToMakeItSmaller = "Divide it into smaller ones.";

   internal static DiagramError From(JavaScriptError error, string description) => error.Code switch
   {
      "LIMIT" => TooLarge(description),
      "UNSUPPORTED_DIAGRAM" => UnknownType(description),
      _ => new DiagramError(description, error.Offset, error.Message)
   };

   static DiagramError UnknownType(string description) => DiagramDescription.FindTypeLine(description) is {} line
                                                             ? new DiagramError(description, line.Offset, $"There is no type of diagram called `{line.Text.Split([' ', '\t'], 2)[0]}`. {FirstLine}")
                                                             : new DiagramError(description, Offset: null, $"There is no diagram in it. {FirstLine}");

   internal static DiagramError NothingToDraw(string description) => new(description, Offset: null, "There is nothing in it that can be drawn.");
   internal static DiagramError TooLarge(string description) => new(description, Offset: null, $"The diagram is too large to be drawn. {HowToMakeItSmaller}");
   internal static DiagramError TooSlow(string description) => new(description, Offset: null, $"The diagram takes longer than {MermaidEngine.MaxDrawingTime.TotalSeconds} seconds to draw. {HowToMakeItSmaller}");
}
