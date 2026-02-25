# ECommerce Modular Monolith (.NET 8)

This repository implements the architecture defined in `ARCHITECTURE.md` using a modular monolith layout.

## Modules
- Catalog
- Cart
- Orders
- Payments
- Users
- Inventory
- Notifications

## Key implementation highlights
- Strict layer dependencies (API -> Application -> Domain, Infrastructure -> Application).
- Order placement flow built around `PlaceOrderCommand` and `OrderPlacedEvent` contract.
- Independent DbContext per module infrastructure project.
- Internal communication using interface injection, in-process domain/integration events, and background workers.
- Azure deployment blueprint via `infra/azure/azure-resources.bicep`.
