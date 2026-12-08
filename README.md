# WWI-API: Customer Order Portal

## About WWI-API

WWI-API is an ASP.NET Core Web API (.NET 9) for Wide World Importers (WWI). It is the back end of the **Customer Order Portal**, a self-service site where WWI customers can find their orders and check delivery status without phoning or emailing the company.

The API reads the Microsoft Wide World Importers sample database through Entity Framework Core and follows a layered design:

| Layer | Folder | Responsibility |
|---|---|---|
| Controllers | `Controllers/` | Receive HTTP requests, validate input, return status codes |
| Services | `Services/` | Business rules (paging, messages, delivery status) and mapping entities to DTOs |
| Repositories | `Repositories/` | Data access with EF Core LINQ queries |
| DTOs | `Data/DTOs/` | The shape of the data the API returns |
| Models | `Models/` | EF Core entities scaffolded from the WWI database |

The project started from the COMP268 (Enterprise Application Development 2) starter code provided by the Business Information Systems faculty at Saskatchewan Polytechnic.

## Architecture

```mermaid
flowchart LR
    C["Client<br/>Swagger UI / .http file"] -->|HTTP GET| CT["OrdersController<br/>/api/orders"]
    CT -->|validates input| S["OrderService<br/>paging, messages, delivery status"]
    S -->|maps entities to DTOs| DTO["DTOs<br/>PagedResultDTO, OrderSummaryDTO,<br/>OrderDetailsDTO, OrderLineDTO"]
    S --> R["OrderRepository<br/>EF Core LINQ queries"]
    R --> DB[("SQL Server<br/>WideWorldImporters<br/>Sales.Orders, OrderLines, Invoices")]

    subgraph CI["GitHub Actions (on push, PR, manual)"]
        direction LR
        A1[Checkout] --> A2[Setup .NET 9] --> A3[Restore] --> A4[Build] --> A5[Format check]
    end
```

## The Development Team

**Team name:** Sprint Connect

| Member | Role | Responsibility this sprint |
|---|---|---|
| Md Alamgir Hossain | Operations Specialist | Repository, README, GitHub Actions workflow, pull request reviews and merges |
| Arijit Chakma | Developer | US1: Find and search for my orders |
| Md Moksudul Haque | Developer | US2: See the delivery status of an order |

Every member shares responsibility for the whole project, from build to deployment.

## Project Vision

For Wide World Importers customers who buy wholesale goods on a regular basis, the Customer Order Portal is an online self-service site where they can find any of their orders, see its delivery status, and reorder the same items in a few clicks. Unlike today, where customers must phone or email the company to get order information, the portal gives them accurate answers at any time from the company's own order data. This reduces routine enquiries for staff and helps customers plan their stock with confidence.

## Current Features

This iteration delivers two user stories from Lab 2. Sign-in is out of scope, so the `customerId` query parameter stands in for the signed-in customer.

### US1: Find and search for my orders

> As a customer, I want to view and search for my orders, so I can quickly find the order I need to check.

`GET /api/orders?customerId={id}&search=&fromDate=&toDate=&page=1`

- AC1: Only the customer's own orders are returned.
- AC2: Each order shows the order number, order date, PO number and expected delivery date, newest first.
- AC3: Search by order number or customer PO number (exact match).
- AC4: Filter by order date range (inclusive). A reversed range returns `400` "Start date must be before end date".
- AC5: "No matching orders found" when nothing matches.
- AC6: 20 orders per page, with the total count.
- AC7: "You have no orders yet" for a customer with no orders.

### US2: See the delivery status of an order

> As a customer, I want to see the delivery status of my order, so that I can plan for its arrival and know when it has been delivered.

`GET /api/orders/{orderId}?customerId={id}`

- AC1: Order details with each item's description, quantity, unit price and line total, plus the order total.
- AC2 to AC5: Status worked out from recorded data, checked in this order:

| Status | Rule (WWI data) |
|---|---|
| Delivered | The invoice has a `ConfirmedDeliveryTime` (shows time and `ConfirmedReceivedBy`) |
| Invoiced, awaiting delivery confirmation | An invoice exists for the order (credit notes ignored) |
| Packed and ready for dispatch | `Sales.Orders.PickingCompletedWhen` is set |
| Order received | None of the above |

- AC6: Four-step tracker: Received, Packed, Invoiced, Delivered.
- AC7: `IsDelayed` is true when the order is not delivered and the expected delivery date has passed.
- AC8: An order that belongs to another customer returns `404` and no order data.

### Backlog

- US3: Reorder items from a previous order.

## Branching Convention

Branches are named by type and purpose:

```
<type>/<owner-or-story>-<short-description>
```

| Type | Used for | Example |
|---|---|---|
| `feature` | Developer work on a user story | `feature/arijit-us1-orders` |
| `fix` | Bug fixes | `fix/startup-config` |
| `ops` | Pipeline and repository setup | `ops/github-actions-workflow` |
| `docs` | README and documentation | `docs/readme-update` |

Rules:

1. Never commit directly to `main`. Branch from the latest `main`.
2. Open a pull request into `main` (from Visual Studio or GitHub) when the work is ready.
3. Another team member reviews the pull request, and the GitHub Actions build must pass before merging.
4. Delete the branch after it is merged.

## GitHub Actions Pipeline

The workflow in `.github/workflows/main.yml` runs on every push and pull request to `main`, and manually from the **Actions** tab (**Run workflow**). Its steps are: checkout code, set up .NET 9, restore dependencies, build the solution, and check code formatting with `dotnet format --verify-no-changes`.

## How To Run This Project

1. Restore the Wide World Importers database on your local SQL Server. A `.bak` file is available from [Microsoft's sample releases](https://github.com/Microsoft/sql-server-samples/releases/tag/wide-world-importers-v1.0).
2. Check the `WWIConString` connection string in `appsettings.json` and change the server name if you do not use `localhost`.
3. Open `WWI.WebAPI.sln` in Visual Studio and run the project.
4. Go to `/swagger` on the https URL. Try `/dbtest` first; it returns "Connected" when the database connection works.
5. Test the endpoints in Swagger or with the saved requests in `WWI.WebAPI.http`.
