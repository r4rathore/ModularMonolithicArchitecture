# StreamingPlatform Modular Monolith (.NET 8 sample)

This repository contains an educational **Modular Monolithic Architecture** for a Netflix-like ecommerce/streaming platform.

## Modules
- Users (Azure Table Storage)
- Subscriptions (SQL Server)
- Orders (SQL Server)
- Payments (SQL Server)
- Transactions (MongoDB)

Each module is split into:
- API layer (`API`)
- Application layer (`Application`)
- Domain layer (`Domain`)
- Infrastructure layer (`Infrastructure`)

## Architecture Diagram
```mermaid
flowchart LR
  C[Client] --> API[StreamingPlatform.Api]
  API --> U[Users Module]
  API --> S[Subscriptions Module]
  API --> O[Orders Module]

  S -->|Direct API| U
  S -->|Direct API| O

  O -->|OrderCreatedEvent| BUS[(In-Memory Event Bus)]
  BUS --> P[Payments Module]
  P -->|PaymentProcessedEvent| BUS
  BUS --> T[Transactions Module]
  BUS --> S
  T -->|TransactionRecordedEvent| BUS
  S -->|SubscriptionActivatedEvent| BUS
```

## Communication Rules
1. **Direct module API calls** use interfaces only (`IUserModuleApi`, `IOrdersModuleApi`).
2. **Event-based communication** uses `IEventBus` and immutable integration events.
3. No module accesses another module's database or internals.

## Database Architecture
- **Users**: Azure Table Storage (`UsersTableStorageOptions` + `TableServiceClient` registration).
- **Subscriptions**: SQL Server (`SubscriptionsDbContext`).
- **Orders**: SQL Server (`OrdersDbContext`).
- **Payments**: SQL Server (`PaymentsDbContext`).
- **Transactions**: MongoDB (`MongoClient`).

## End-to-End Demo Flow
1. Register user (`POST /api/users/register`).
2. Submit subscription request (`POST /api/subscriptions/subscribe`).
3. Subscription module validates user through `IUserModuleApi`.
4. Subscription module creates order through `IOrdersModuleApi`.
5. Orders publishes `OrderCreatedEvent`.
6. Payments handles event and publishes `PaymentProcessedEvent`.
7. Transactions and Subscriptions handle payment event.
8. Transaction is recorded and subscription activated.

## Run locally
1. Install .NET 8 SDK.
2. Update connection strings in `src/API/StreamingPlatform.Api/appsettings.json`.
3. Run:
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project src/API/StreamingPlatform.Api/StreamingPlatform.Api.csproj
   ```
4. Open Swagger at `/swagger`.
