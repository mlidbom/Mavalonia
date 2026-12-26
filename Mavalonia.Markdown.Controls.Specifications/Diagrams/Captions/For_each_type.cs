using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

public class For_each_type
{
   ///<summary>A diagram of each type that can be drawn, by the name that Mermaid's page on the type has.</summary>
   static readonly Dictionary<string, string> DrawnByMermaidsPage = new()
   {
      ["architecture"] = "architecture-beta\n    group api(cloud)[API]\n    service db(database)[Database] in api",
      ["block"] = "block-beta\n    columns 2\n    a b",
      ["c4"] = "C4Context\n    Person(a, \"A\", \"One\")\n    System(b, \"B\", \"Two\")\n    Rel(a, b, \"uses\")",
      ["classDiagram"] = "classDiagram\n    A <|-- B",
      ["entityRelationshipDiagram"] = "erDiagram\n    A ||--o{ B : has",
      ["flowchart"] = "flowchart TD\n    a --> b",
      ["gantt"] = "gantt\n    title A plan\n    dateFormat YYYY-MM-DD\n    section One\n    A task :a1, 2026-01-01, 30d",
      ["gitgraph"] = "gitGraph\n    commit\n    branch other\n    commit",
      ["kanban"] = "kanban\n    todo[Todo]\n        a[A task]",
      ["mindmap"] = "mindmap\n    root\n        one\n        two",
      ["packet"] = "packet-beta\n    0-15: \"One\"\n    16-31: \"Two\"",
      ["pie"] = "pie title Pets\n    \"Dogs\" : 3\n    \"Cats\" : 2",
      ["quadrantChart"] = "quadrantChart\n    x-axis Low --> High\n    y-axis Low --> High\n    A: [0.3, 0.6]",
      ["radar"] = "radar-beta\n    axis a[\"A\"], b[\"B\"], c[\"C\"]\n    curve x[\"X\"]{1, 2, 3}",
      ["requirementDiagram"] = "requirementDiagram\n    requirement one {\n        id: 1\n        text: a text\n    }",
      ["sankey"] = "sankey-beta\n\na,b,3\na,c,2",
      ["sequenceDiagram"] = "sequenceDiagram\n    A->>B: hello",
      ["stateDiagram"] = "stateDiagram-v2\n    [*] --> One\n    One --> [*]",
      ["timeline"] = "timeline\n    title Years\n    2025 : One\n    2026 : Two",
      ["treeView"] = "treeView-beta\n    \"root\"\n        \"one\"",
      ["treemap"] = "treemap-beta\n    \"One\"\n        \"A\": 3\n        \"B\": 2",
      ["userJourney"] = "journey\n    title A day\n    section Morning\n      Wake up: 3: Me",
      ["venn"] = "venn-beta\n    set A\n    set B\n    union A,B",
      ["xyChart"] = "xychart-beta\n    x-axis [a, b, c]\n    bar [1, 2, 3]"
   };

   [XFOnUIThread] public void that_can_be_drawn_there_are_links_to_a_page_of_its_own_on_reading_it_and_to_Mermaids_page_on_it()
   {
      var pagesOnReading = new HashSet<string>();
      foreach(var (mermaidsPage, description) in DrawnByMermaidsPage)
      {
         var links = LinksOf(description, isDrawn: true);
         links.Skip(1).Must().SequenceEqual([$"https://mermaid.js.org/syntax/{mermaidsPage}.html"]);
         pagesOnReading.Add(links[0]);
      }

      pagesOnReading.Count.Must().Be(DrawnByMermaidsPage.Count);
   }

   [XFOnUIThread] public void a_use_case_diagram_which_cannot_be_drawn_has_them_too() =>
      LinksOf("usecase\n    Customer --> Order", isDrawn: false).Must().SequenceEqual(["https://www.visual-paradigm.com/guide/uml-unified-modeling-language/what-is-use-case-diagram/", "https://mermaid.js.org/syntax/usecase.html"]);

   public class said_otherwise : For_each_type
   {
      static readonly string[] OfAClassDiagram = [ShownLink.OnReadingClassDiagrams, ShownLink.OnWritingClassDiagrams];

      [XFOnUIThread] public void in_capitals_they_are_the_same() => LinksOf("CLASSDIAGRAM\n    A <|-- B", isDrawn: true).Must().SequenceEqual(OfAClassDiagram);
      [XFOnUIThread] public void after_front_matter_they_are_the_same() => LinksOf("---\ntitle: flowchart\n---\nclassDiagram\n    A <|-- B", isDrawn: true).Must().SequenceEqual(OfAClassDiagram);
      [XFOnUIThread] public void after_empty_lines_comments_and_directives_they_are_the_same() => LinksOf("\n%% flowchart\n%%{init: {\"theme\": \"dark\"}}%%\n\n  classDiagram\n    A <|-- B", isDrawn: true).Must().SequenceEqual(OfAClassDiagram);
      [XFOnUIThread] public void a_graph_is_a_flowchart() => LinksOf("graph TD;\n    a --> b", isDrawn: true).Must().SequenceEqual(LinksOf("flowchart TD\n    a --> b", isDrawn: true));
   }

   ///<summary>Where the links lead that are shown while the pointer is at the diagram of <paramref name="description"/>, or at the code when it isn't drawn.</summary>
   static IReadOnlyList<string> LinksOf(string description, bool isDrawn)
   {
      var view = new ViewInAWindow(ADiagram.InMarkdown(description));
      view.Window.RenderFramesUntil(() => IsDrawn() == isDrawn);
      view.Window.MoveThePointerTo(view.Window.PointOf(view.View, view.BoundsOf(description).Center));
      return [..ShownLink.In(view).Select(it => it.Target)];

      bool IsDrawn() => view.View.BoundsOf(view.RangeOf(description)).Count == 1 && view.BoundsOf(description) == view.BoundsOf(description.TrimStart()[..3]);
   }
}
