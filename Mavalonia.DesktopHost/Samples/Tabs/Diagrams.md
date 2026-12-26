# Diagrams

Code in the language `mermaid` is shown as the diagram that it describes. Copy a block into the editor to see the diagram below its code, and to change it there.

The classes of a shop:

```mermaid
classDiagram
    class Order {
        <<aggregate>>
        +Guid Id
        -OrderStatus status
        +AddLine(Product product, int quantity) void
        +Total() Money
    }
    class OrderLine {
        +int Quantity
        +Money Price
    }
    class IPayable {
        <<interface>>
        +Pay(Money amount) Receipt
    }
    IPayable <|.. Order
    Order "1" *-- "1..*" OrderLine : contains
    Customer "1" o-- "0..*" Order : places
```

Its tables:

```mermaid
erDiagram
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--|{ ORDER_LINE : contains
    PRODUCT ||--o{ ORDER_LINE : "is ordered in"
    CUSTOMER {
        uuid id PK
        string name
        string email UK
    }
    ORDER {
        uuid id PK
        uuid customer_id FK
        date placed_at
    }
    ORDER_LINE {
        uuid order_id FK
        uuid product_id FK
        int quantity
    }
    PRODUCT {
        uuid id PK
        string sku UK
    }
```

What happens when a customer pays:

```mermaid
sequenceDiagram
    actor Customer
    participant Shop
    participant Bank
    Customer->>Shop: Pay
    Shop->>+Bank: Reserve the amount
    alt there is money
        Bank-->>Shop: Reserved
        Shop-->>Customer: Receipt
    else there is none
        Bank-->>-Shop: Refused
        Shop-->>Customer: Ask for another card
    end
```

What becomes of an order:

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Placed : place
    Placed --> Paid : pay
    Placed --> Cancelled : cancel
    Paid --> Shipped : ship
    Shipped --> [*]
    Cancelled --> [*]
```

One that is wider than there's room for, and is made smaller:

```mermaid
flowchart LR
    a([Order placed]) --> b{In stock?}
    b -->|yes| c[Pick it] --> d[Pack it] --> e[Hand it over] --> f[Deliver it] --> g([Order done])
    b -->|no| h[Order more] --> i[Wait] --> j[Receive it] --> c
```

One with an error in it, on its third line:

```mermaid
flowchart TD
    a --> b
    b --> --> c
```
