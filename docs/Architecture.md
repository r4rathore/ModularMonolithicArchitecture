# Modular Monolith Architecture Notes

## 1) Module Boundaries
- `StreamingPlatform.Modules.Users`: user profile/account boundary. Exposes `IUserModuleApi` only.
- `StreamingPlatform.Modules.Subscriptions`: subscription lifecycle boundary. Uses direct APIs (`IUserModuleApi`, `IOrdersModuleApi`) and handles payment events.
- `StreamingPlatform.Modules.Orders`: order creation/lifecycle boundary. Publishes `OrderCreatedEvent`.
- `StreamingPlatform.Modules.Payments`: payment processing boundary. Handles `OrderCreatedEvent` and publishes `PaymentProcessedEvent`.
- `StreamingPlatform.Modules.Transactions`: immutable transaction log boundary. Handles `PaymentProcessedEvent` and publishes `TransactionRecordedEvent`.

No module can reference another module's infrastructure or database context; cross-module communication is done through public interfaces/events.

## 2) API vs Event Communication
- **Direct API (in-process)** is used for synchronous validation/orchestration:
  - Subscriptions -> Users (`GetByIdAsync`) for user validation.
  - Subscriptions -> Orders (`CreateOrderAsync`) to place an order.
- **Event-based communication** is used for asynchronous business propagation:
  - `OrderCreatedEvent` -> Payments
  - `PaymentProcessedEvent` -> Transactions + Subscriptions
  - `SubscriptionActivatedEvent` + `TransactionRecordedEvent` are emitted as completion events.

## 3) Polyglot Persistence in one deployable app
- Users module: Azure Table Storage (`TableServiceClient`).
- Subscriptions/Orders/Payments modules: SQL Server (`DbContext` per module).
- Transactions module: MongoDB (`MongoClient` + document model).

## 4) Migration Path to Microservices
Because dependencies are through contracts and events:
1. Move one module (e.g., Payments) into its own service.
2. Replace in-process event bus with broker integration (e.g., Azure Service Bus/Kafka).
3. Keep contracts/events unchanged to reduce refactoring.
4. Convert direct API interfaces to HTTP/gRPC client adapters.
5. Maintain module-owned data stores as independent service databases.
