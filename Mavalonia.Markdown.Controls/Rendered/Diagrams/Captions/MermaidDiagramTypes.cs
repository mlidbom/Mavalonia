using Mavalonia.Markdown.Diagrams;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>The types of diagrams that are described in Mermaid.</summary>
static class MermaidDiagramTypes
{
   const string PageOnSequenceDiagrams = "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/what-is-sequence-diagram/";

   static readonly DiagramType Flowchart = Type("Flowchart", "https://creately.com/guides/flowchart-symbols/", "flowchart");
   static readonly DiagramType C4 = Type("C4 diagram", "https://c4model.com/introduction", "c4");
   static readonly DiagramType Requirement = Type("Requirement diagram", "https://en.wikipedia.org/wiki/Requirement_diagram", "requirementDiagram");
   static readonly DiagramType UseCase = Type("Use case diagram", "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/what-is-use-case-diagram/", "usecase");

   ///<summary>By the word that a description starts with, in any case, though Mermaid takes most of them in one alone: with an error in it too, a person finds the pages about the type.</summary>
   static readonly Dictionary<string, DiagramType> ByKeyword = new(StringComparer.OrdinalIgnoreCase)
   {
      ["agentflow"] = TypeOfMermaidsOwn("Agent flow", "agentflow"),
      ["architecture"] = Type("Architecture diagram", "https://learn.microsoft.com/en-us/azure/well-architected/architect-role/design-diagrams", "architecture"),
      ["block"] = Type("Block diagram", "https://en.wikipedia.org/wiki/Block_diagram", "block"),
      ["C4"] = C4,
      ["C4Component"] = C4,
      ["C4Container"] = C4,
      ["C4Context"] = C4,
      ["C4Deployment"] = C4,
      ["C4Dynamic"] = C4,
      ["classDiagram"] = Type("Class diagram", "https://www.visual-paradigm.com/guide/uml-unified-modeling-language/uml-class-diagram-tutorial/", "classDiagram"),
      ["cynefin"] = Type("Cynefin framework", "https://en.wikipedia.org/wiki/Cynefin_framework", "cynefin"),
      ["erDiagram"] = Type("ER diagram", "https://creately.com/guides/crows-foot-notation/", "entityRelationshipDiagram"),
      ["eventmodeling"] = Type("Event model", "https://eventmodeling.org/posts/what-is-event-modeling/", "eventmodeling"),
      ["flowchart"] = Flowchart,
      ["gantt"] = Type("Gantt chart", "https://www.atlassian.com/agile/project-management/gantt-chart", "gantt"),
      ["gitGraph"] = Type("Git graph", "https://git-scm.com/book/en/v2/Git-Branching-Branches-in-a-Nutshell", "gitgraph"),
      ["graph"] = Flowchart,
      ["ishikawa"] = Type("Fishbone diagram", "https://en.wikipedia.org/wiki/Ishikawa_diagram", "ishikawa"),
      ["journey"] = Type("User journey", "https://www.nngroup.com/articles/journey-mapping-101/", "userJourney"),
      ["json"] = TypeOfMermaidsOwn("JSON", "json"),
      ["kanban"] = Type("Kanban board", "https://www.atlassian.com/agile/kanban/boards", "kanban"),
      ["mindmap"] = Type("Mind map", "https://www.mindmapping.com/mind-map", "mindmap"),
      ["packet"] = Type("Packet diagram", "https://en.wikipedia.org/wiki/IPv4#Header", "packet"),
      ["pie"] = Type("Pie chart", "https://www.atlassian.com/data/charts/pie-chart-complete-guide", "pie"),
      ["quadrantChart"] = Type("Quadrant chart", "https://www.nngroup.com/articles/prioritization-matrices/", "quadrantChart"),
      ["radar"] = Type("Radar chart", "https://en.wikipedia.org/wiki/Radar_chart", "radar"),
      ["railroad"] = Type("Railroad diagram", "https://en.wikipedia.org/wiki/Syntax_diagram", "railroad"),
      ["requirement"] = Requirement,
      ["requirementDiagram"] = Requirement,
      ["sankey"] = Type("Sankey diagram", "https://www.data-to-viz.com/graph/sankey.html", "sankey"),
      ["sequenceDiagram"] = Type("Sequence diagram", PageOnSequenceDiagrams, "sequenceDiagram"),
      ["stateDiagram"] = Type("State diagram", "https://www.baeldung.com/cs/uml-state-diagrams", "stateDiagram"),
      ["swimlane"] = Type("Swimlane diagram", "https://en.wikipedia.org/wiki/Swimlane", "swimlanes"),
      ["timeline"] = Type("Timeline", "https://en.wikipedia.org/wiki/Timeline", "timeline"),
      ["treemap"] = Type("Treemap", "https://www.nngroup.com/articles/treemaps/", "treemap"),
      ["treeView"] = Type("Tree view", "https://en.wikipedia.org/wiki/Tree_structure", "treeView"),
      ["usecase"] = UseCase,
      ["usecaseDiagram"] = UseCase, // It isn't Mermaid's, but the likeliest mistake, as others end so.
      ["venn"] = Type("Venn diagram", "https://en.wikipedia.org/wiki/Venn_diagram", "venn"),
      ["wardley"] = Type("Wardley map", "https://learnwardleymapping.com/", "wardley"),
      ["xychart"] = Type("XY chart", "https://www.atlassian.com/data/charts/essential-chart-types-for-data-visualization", "xyChart"),
      ["yaml"] = TypeOfMermaidsOwn("YAML", "json"),
      ["zenuml"] = Type("ZenUML sequence diagram", PageOnSequenceDiagrams, "zenuml")
   };

   static DiagramType Type(string name, string pageOnReading, string mermaidsPage) => new(name, pageOnReading, GetMermaidsAddress(mermaidsPage));

   ///<summary>A type that only Mermaid's own page is about.</summary>
   static DiagramType TypeOfMermaidsOwn(string name, string mermaidsPage) => Type(name, GetMermaidsAddress(mermaidsPage), mermaidsPage);

   static string GetMermaidsAddress(string page) => $"https://mermaid.js.org/syntax/{page}.html";

   ///<summary>The type of the diagram that <paramref name="description"/> describes, also when there's an error in it. Null when it doesn't start with a type that is known.</summary>
   internal static DiagramType? Of(string description) => DiagramDescription.FindTypeLine(description) is {} line ? ByKeyword.GetValueOrDefault(KeywordOf(line.Text)) : null;

   ///<summary>What follows the word that says the type is something else, such as a version in <c>stateDiagram-v2</c> and <c>sankey-beta</c>, or the direction in <c>gitGraph:</c>.</summary>
   static string KeywordOf(string typeLine) => string.Concat(typeLine.TakeWhile(char.IsAsciiLetterOrDigit));
}
