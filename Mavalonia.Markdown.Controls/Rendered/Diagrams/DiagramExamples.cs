namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>One of each type that a person can insert, and of C4 one in each of its two syntaxes. Both the text and the window in which it's edited can draw each, and in that window a person can edit each in the diagram itself.</summary>
static class DiagramExamples
{
   ///<summary>Of the types that the diagram editor has buttons for adding to.</summary>
   internal static readonly IReadOnlyList<DiagramExample> WithButtons =
   [
      new("""
      classDiagram
          class Customer {
              +String name
          }
          class Order {
              +Date placedAt
              +total() Money
          }
          Customer --> Order : places
      """),
      new("""
      sequenceDiagram
          participant Customer
          participant Shop
          Customer->>Shop: Place order
          Shop-->>Customer: Confirm order
      """),
      new("""
      stateDiagram-v2
          [*] --> Open
          Open --> Paid : pay
          Paid --> [*]
      """),
      new("""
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
      """),
      new("""
      flowchart LR
          A[Receive order] --> B{Is it paid?}
          B -->|Yes| C[Send it]
          B -->|No| D[Remind customer]
      """)
   ];

   ///<summary>Of the other types, by the names of these.</summary>
   internal static readonly IReadOnlyList<DiagramExample> Others =
   [
      new("""
      agentflow-beta LR
          flow support["Answer a customer"]
              read["Read the question"]@{ shape: task }
              known["Is the answer known?"]@{ shape: decision }
              reply["Reply"]@{ shape: task }
              ask["Ask a colleague"]@{ shape: task }
              read --> known
              known -->|Yes| reply
              known -->|No| ask
          end
      """),
      new("""
      architecture-beta
          group shop(cloud)[Shop]
          service web(server)[Web server] in shop
          service data(database)[Database] in shop
          web:R --> L:data
      """),
      new("""
      block
          columns 2
          a["Web server"] b["Database"]
          a --> b
      """),
      new("""
      C4Context
          title Shop
          Person(customer, "Customer")
          System(shop, "Shop")
          Rel(customer, shop, "Orders from")
      """),
      new("""
      c4-beta container
          person customer "Customer"
          softwareSystem shop "Shop" {
              container site "Web site"
              container data "Database"
          }
          customer --> site : "Orders from"
          site --> data : "Stores orders in"
      """, name: "C4 diagram, newer syntax"),
      new("""
      cynefin-beta
          complex
              "Find out what customers want"
          complicated
              "Make the site faster"
          clear
              "Send an order"
          chaotic
              "The site is down"
      """),
      new("""
      eventmodeling
          tf 01 ui Cart
          tf 02 command PlaceOrder
          tf 03 event OrderPlaced
          tf 04 readmodel OrdersToSend
      """),
      new("""
      ishikawa-beta
          Late delivery
          Warehouse
              Out of stock
              Wrong address
          Carrier
              Bad weather
              Too few cars
      """),
      new("""
      gantt
          title Release
          dateFormat YYYY-MM-DD
          section Build
              Design : design, 2027-01-04, 5d
              Code : after design, 10d
      """),
      new("""
      gitGraph
          commit
          branch feature
          checkout feature
          commit
          checkout main
          merge feature
      """),
      new("""
      json
      {
          "order": 1042,
          "customer": { "name": "Anna", "city": "Oslo" },
          "books": ["Dune", "Emma"]
      }
      """),
      new("""
      kanban
          todo[To do]
              write[Write it]
          doing[Doing]
              test[Test it]
      """),
      new("""
      mindmap
          root((Shop))
              Customers
              Orders
      """),
      new("""
      packet
          0-15: "Source port"
          16-31: "Destination port"
      """),
      new("""
      pie
          title Orders
          "Paid" : 70
          "Open" : 30
      """),
      new("""
      quadrantChart
          title What to do first
          x-axis Little work --> Much work
          y-axis Little value --> Much value
          Search: [0.3, 0.8]
          Themes: [0.7, 0.3]
      """),
      new("""
      radar-beta
          axis speed["Speed"], price["Price"], quality["Quality"]
          curve ours["Ours"]{4, 3, 5}
          curve theirs["Theirs"]{3, 5, 2}
      """),
      new("""
      railroad-ebnf-beta
          size = "small" | "medium" | "large" ;
          payment = "card" | "invoice" ;
      """),
      new("""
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
      """),
      new("""
      sankey-beta
      Orders,Paid,70
      Orders,Open,30
      """),
      new("""
      swimlane-beta LR
          subgraph customer [Customer]
              order[Place order]
              pay[Pay]
          end
          subgraph shop [Shop]
              confirm[Confirm order]
              send[Send it]
          end
          order --> confirm
          confirm --> pay
          pay --> send
      """),
      new("""
      timeline
          title Releases
          2025 : First version
          2026 : Diagrams
      """),
      new("""
      treeView-beta
          "src"
              "Order.cs"
              "Shop.cs"
      """),
      new("""
      treemap-beta
          "Shop"
              "Books": 40
              "Music": 20
      """),
      new("""
      usecase
          actor Customer
          Customer --> "Place order"
          Customer --> "Pay"
      """),
      new("""
      journey
          title Buy a book
          section Order
              Find it: 4: Customer
              Pay: 2: Customer
      """),
      new("""
      venn-beta
          set A["Fast"]
          set B["Cheap"]
          union A,B["Popular"]
      """),
      new("""
      wardley-beta
          anchor Customer [0.95, 0.60]
          component Shop [0.75, 0.50]
          component Payment [0.45, 0.60]
          component Hosting [0.20, 0.90]
          Customer -> Shop
          Shop -> Payment
          Shop -> Hosting
      """),
      new("""
      xychart-beta
          title "Orders"
          x-axis [Jan, Feb, Mar]
          y-axis "Number" 0 --> 100
          bar [30, 55, 80]
      """),
      new("""
      yaml
      order: 1042
      customer:
          name: Anna
          city: Oslo
      books:
          - Dune
          - Emma
      """),
      new("""
      zenuml
          Customer
          Shop
          Customer->Shop: Place order
          Shop->Customer: Confirm order
      """)
   ];
}
