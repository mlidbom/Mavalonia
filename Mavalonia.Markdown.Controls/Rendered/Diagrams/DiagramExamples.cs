namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>A small diagram of each type that a person can insert, to start from. Both the text and the window in which it's edited can draw each.</summary>
static class DiagramExamples
{
   ///<summary>Of the types that the diagram editor has buttons for adding to.</summary>
   internal static readonly IReadOnlyList<string> WithButtons =
   [
      """
      classDiagram
          class Customer {
              +String name
          }
          class Order {
              +Date placedAt
              +total() Money
          }
          Customer --> Order : places
      """,
      """
      sequenceDiagram
          participant Customer
          participant Shop
          Customer->>Shop: Place order
          Shop-->>Customer: Confirm order
      """,
      """
      stateDiagram-v2
          [*] --> Open
          Open --> Paid : pay
          Paid --> [*]
      """,
      """
      erDiagram
          CUSTOMER ||--o{ ORDER : places
          CUSTOMER {
              int id PK
              string name
          }
          ORDER {
              int id PK
              date placed_at
          }
      """,
      """
      flowchart LR
          A[Receive order] --> B{Is it paid?}
          B -->|Yes| C[Send it]
          B -->|No| D[Remind customer]
      """
   ];

   ///<summary>Of the other types, by the names of these.</summary>
   internal static readonly IReadOnlyList<string> Others =
   [
      """
      architecture-beta
          group shop(cloud)[Shop]
          service web(server)[Web server] in shop
          service data(database)[Database] in shop
          web:R --> L:data
      """,
      """
      block
          columns 2
          a["Web server"] b["Database"]
          a --> b
      """,
      """
      C4Context
          title Shop
          Person(customer, "Customer")
          System(shop, "Shop")
          Rel(customer, shop, "Orders from")
      """,
      """
      gantt
          title Release
          dateFormat YYYY-MM-DD
          section Build
              Design : design, 2027-01-04, 5d
              Code : after design, 10d
      """,
      """
      gitGraph
          commit
          branch feature
          checkout feature
          commit
          checkout main
          merge feature
      """,
      """
      kanban
          todo[To do]
              write[Write it]
          doing[Doing]
              test[Test it]
      """,
      """
      mindmap
          root((Shop))
              Customers
              Orders
      """,
      """
      packet
          0-15: "Source port"
          16-31: "Destination port"
      """,
      """
      pie
          title Orders
          "Paid" : 70
          "Open" : 30
      """,
      """
      quadrantChart
          title What to do first
          x-axis Little work --> Much work
          y-axis Little value --> Much value
          Search: [0.3, 0.8]
          Themes: [0.7, 0.3]
      """,
      """
      radar-beta
          axis speed["Speed"], price["Price"], quality["Quality"]
          curve ours["Ours"]{4, 3, 5}
          curve theirs["Theirs"]{3, 5, 2}
      """,
      """
      requirementDiagram
          requirement fast {
              id: 1
              text: It responds within a second
              risk: high
              verifymethod: test
          }
          element shop {
              type: system
          }
          shop - satisfies -> fast
      """,
      """
      sankey-beta
      Orders,Paid,70
      Orders,Open,30
      """,
      """
      timeline
          title Releases
          2025 : First version
          2026 : Diagrams
      """,
      """
      treeView-beta
          "src"
              "Order.cs"
              "Shop.cs"
      """,
      """
      treemap-beta
          "Shop"
              "Books": 40
              "Music": 20
      """,
      """
      usecase
          actor Customer
          Customer --> "Place order"
          Customer --> "Pay"
      """,
      """
      journey
          title Buy a book
          section Order
              Find it: 4: Customer
              Pay: 2: Customer
      """,
      """
      venn-beta
          set A["Fast"]
          set B["Cheap"]
          union A,B["Popular"]
      """,
      """
      xychart-beta
          title "Orders"
          x-axis [Jan, Feb, Mar]
          y-axis "Number" 0 --> 100
          bar [30, 55, 80]
      """
   ];
}
