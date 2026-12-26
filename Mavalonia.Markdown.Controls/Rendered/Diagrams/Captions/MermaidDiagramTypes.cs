namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>The types of diagrams that are described in Mermaid: all that <see cref="MermaidDiagramRenderer"/> draws, and use case diagrams, which it doesn't, so that a person who describes one still finds the pages about them.</summary>
static class MermaidDiagramTypes
{
   static readonly DiagramType Flowchart = Type("Flowchart", "https://creately.com/guides/flowchart-symbols/", "flowchart");
   static readonly DiagramType C4 = Type("C4 diagram", "https://c4model.com/introduction", "c4");
   static readonly DiagramType Requirement = Type("Requirement diagram", "https://en.wikipedia.org/wiki/Requirement_diagram", "requirementDiagram");
   static readonly DiagramType UseCase = Type("Use case diagram", "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/what-is-use-case-diagram/", "usecase");

   ///<summary>By the word that a description starts with, which Mermaider takes in any case.</summary>
   static readonly Dictionary<string, DiagramType> ByKeyword = new(StringComparer.OrdinalIgnoreCase)
   {
      ["architecture"] = Type("Architecture diagram", "https://learn.microsoft.com/en-us/azure/well-architected/architect-role/design-diagrams", "architecture"),
      ["block"] = Type("Block diagram", "https://en.wikipedia.org/wiki/Block_diagram", "block"),
      ["C4Component"] = C4,
      ["C4Container"] = C4,
      ["C4Context"] = C4,
      ["C4Deployment"] = C4,
      ["C4Dynamic"] = C4,
      ["classDiagram"] = Type("Class diagram", "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/uml-class-diagram-tutorial/", "classDiagram"),
      ["erDiagram"] = Type("ER diagram", "https://creately.com/guides/crows-foot-notation/", "entityRelationshipDiagram"),
      ["flowchart"] = Flowchart,
      ["gantt"] = Type("Gantt chart", "https://www.atlassian.com/agile/project-management/gantt-chart", "gantt"),
      ["gitGraph"] = Type("Git graph", "https://git-scm.com/book/en/v2/Git-Branching-Branches-in-a-Nutshell", "gitgraph"),
      ["graph"] = Flowchart,
      ["journey"] = Type("User journey", "https://www.nngroup.com/articles/journey-mapping-101/", "userJourney"),
      ["kanban"] = Type("Kanban board", "https://www.atlassian.com/agile/kanban/boards", "kanban"),
      ["mindmap"] = Type("Mind map", "https://www.mindmapping.com/mind-map", "mindmap"),
      ["packet"] = Type("Packet diagram", "https://en.wikipedia.org/wiki/IPv4#Header", "packet"),
      ["pie"] = Type("Pie chart", "https://www.atlassian.com/data/charts/pie-chart-complete-guide", "pie"),
      ["quadrantChart"] = Type("Quadrant chart", "https://www.nngroup.com/articles/prioritization-matrices/", "quadrantChart"),
      ["radar"] = Type("Radar chart", "https://en.wikipedia.org/wiki/Radar_chart", "radar"),
      ["requirement"] = Requirement,
      ["requirementDiagram"] = Requirement,
      ["sankey"] = Type("Sankey diagram", "https://www.data-to-viz.com/graph/sankey.html", "sankey"),
      ["sequenceDiagram"] = Type("Sequence diagram", "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/what-is-sequence-diagram/", "sequenceDiagram"),
      ["stateDiagram"] = Type("State diagram", "https://www.baeldung.com/cs/uml-state-diagrams", "stateDiagram"),
      ["timeline"] = Type("Timeline", "https://en.wikipedia.org/wiki/Timeline", "timeline"),
      ["treemap"] = Type("Treemap", "https://www.nngroup.com/articles/treemaps/", "treemap"),
      ["treeView"] = Type("Tree view", "https://en.wikipedia.org/wiki/Tree_structure", "treeView"),
      ["usecase"] = UseCase,
      ["usecaseDiagram"] = UseCase,
      ["venn"] = Type("Venn diagram", "https://en.wikipedia.org/wiki/Venn_diagram", "venn"),
      ["xychart"] = Type("XY chart", "https://www.atlassian.com/data/charts/essential-chart-types-for-data-visualization", "xyChart")
   };

   static DiagramType Type(string name, string pageOnReading, string mermaidsPage) => new(name, pageOnReading, $"https://mermaid.js.org/syntax/{mermaidsPage}.html");

   ///<summary>The type of the diagram that <paramref name="description"/> describes, also when there's an error in it. Null when it doesn't start with a type that is known.</summary>
   internal static DiagramType? Of(string description) => ByKeyword.GetValueOrDefault(KeywordOf(FirstLineOf(description)));

   ///<summary>What follows the word that says the type is something else, such as a version in <c>stateDiagram-v2</c> and <c>sankey-beta</c>, or the direction in <c>gitGraph:</c>.</summary>
   static string KeywordOf(string firstLine) => string.Concat(firstLine.TakeWhile(char.IsAsciiLetterOrDigit));

   ///<summary>The first line that isn't empty, a comment, or of the front matter, which is between two lines of <c>---</c>. Empty when there is none.</summary>
   static string FirstLineOf(string description)
   {
      var isInTheFrontMatter = false;
      foreach(var line in description.AsSpan().EnumerateLines())
      {
         var text = line.Trim();
         if(text is "---") isInTheFrontMatter = !isInTheFrontMatter;
         else if(!isInTheFrontMatter && text.Length > 0 && !text.StartsWith("%%")) return text.ToString();
      }

      return "";
   }
}
