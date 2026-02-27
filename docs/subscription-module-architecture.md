# Modular Monolith Blueprint (.NET 8)

## 1) Proposed solution structure

```text
src/
  Api/
  BuildingBlocks/
  Modules/
    Subscription/
      Module/
        Domain/
        Application/
        Infrastructure/
        Module.cs
```

- `Api`: composition root, transport concerns, endpoint mapping only.
- `BuildingBlocks`: reusable cross-cutting infrastructure (middleware, MediatR behaviors, outbox primitives).
- `Modules/Subscription`: self-contained business module with DDD layers.

## 2) Module boundaries

- Subscription owns lifecycle and pricing state for customer plans.
- No direct reads/writes to other module tables.
- Integration only through events (`IDomainEvent`) or public interfaces/contracts.

## 3) Responsibilities per module

- **Domain**: aggregate behaviors, invariants, value objects, domain events.
- **Application**: commands + handlers, use-case orchestration, repository abstractions.
- **Infrastructure**: EF Core persistence, mappings, repositories.
- **Module.cs**: public facade (DI registration + API endpoint mapping).

## 4) Cross-cutting concerns strategy

- Global exception middleware centralizes API error responses.
- Serilog handles structured logs via host configuration.
- MediatR validation behavior enforces command-level input rules.
- MediatR transaction behavior coordinates unit-of-work boundaries over module DbContexts.
- Idempotency behavior (request-id based) protects payment-like commands from duplicates.
- Optional outbox writes integration events transactionally in module schema.

## 5) Data isolation strategy

- Single physical DB, separate schema per module (`subscription`, `payment`, etc.).
- Every module has its own DbContext and migrations history table.
- No FK across schemas; references are plain IDs.

---

## Subscription module implementation summary

### Domain entities
- `SubscriptionAggregate`: create, upgrade, cancel, renew methods with invariant checks.

### Value objects
- `SubscriptionPlan`: controlled plan catalog (`Basic`, `Standard`, `Premium`) with prices.

### Domain events
- `SubscriptionCreatedDomainEvent`
- `SubscriptionUpgradedDomainEvent`
- `SubscriptionCancelledDomainEvent`
- `SubscriptionRenewedDomainEvent`

### Commands + handlers (MediatR)
- `CreateSubscriptionCommand` / handler
- `UpgradeSubscriptionCommand` / handler
- `CancelSubscriptionCommand` / handler
- `RenewSubscriptionCommand` / handler

### EF Core configuration
- `SubscriptionDbContext` with schema `subscription`.
- `SubscriptionConfiguration` maps aggregate to `subscription.subscriptions`.
- `OutboxConfiguration` maps `subscription.outbox_messages`.

### Module registration extension
- `AddSubscriptionModule(...)` registers DbContext, repository, MediatR.
- `MapSubscriptionEndpoints(...)` exposes HTTP facade (no internal leakage).

### Example API usage
- `POST /api/subscriptions` body:
```json
{ "customerId": "GUID", "planName": "Premium" }
```
- `PUT /api/subscriptions/{id}/upgrade` body:
```json
{ "newPlanName": "Standard" }
```
- `PUT /api/subscriptions/{id}/cancel`
- `PUT /api/subscriptions/{id}/renew`

---

## Architectural reasoning

- Rich domain methods keep invariants close to state transitions and avoid anemic data containers.
- Application layer remains thin and orchestrates persistence + event publication.
- Infrastructure depends inward on abstractions, preserving Clean Architecture direction.
- Module facade is the only public entry point to keep internals isolated.
- Cross-cutting behaviors are generic and reusable by all modules without coupling business logic.

---

## EF Core database strategy

### 1) Schema layout
- `subscription.*` for subscription tables + outbox.
- `payment.*`, `catalog.*`, `identity.*` for other modules (same physical DB).
- IDs exchanged across module boundaries; no cross-schema FK constraints.

### 2) DbContext structure
- One DbContext per module (`SubscriptionDbContext`, `PaymentDbContext`, etc.).
- Register each DbContext independently in module `Module.cs`.

### 3) Migration strategy
- Keep migrations per module assembly/folder.
- Separate migration history table per module/schema (recommended naming convention).
- Deploy migrations in deterministic order during startup pipeline/CI.

### 4) Indexing strategy
- Subscription: index `(CustomerId, IsCancelled)` for active-subscription lookups.
- Renewal processing: index `NextRenewalOnUtc` for due-renewal scans.
- Outbox: index `ProcessedOnUtc` for pending-message polling.

### 5) Performance considerations
- Avoid chatty cross-module joins; resolve read models in application layer if needed.
- Use pagination and projection for query endpoints.
- Keep transactional boundaries module-local.
- Batch outbox dispatching and renewal jobs.
