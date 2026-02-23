# Amazon-like eCommerce Sample (ASP.NET Core Modular Monolith)

This sample demonstrates a **Modular Monolithic Architecture** using **ASP.NET Core (C#)** with strong boundaries and clean coding principles.

## Design Goals
- One deployable application
- Clear business modules (`Users`, `Catalog`, `Orders`)
- Explicit module contracts (interfaces)
- No direct cross-module data access
- Simple in-memory persistence for learning/demo

## Solution Structure
- `src/ECommerce.Api` – composition root and HTTP endpoints
- `src/ECommerce.BuildingBlocks` – shared primitives (result pattern, events, abstractions)
- `src/Modules.Users` – user registration and lookup
- `src/Modules.Catalog` – product listing, pricing, stock
- `src/Modules.Orders` – order placement workflow
- `tests/ECommerce.ArchitectureTests` – module boundary checks (starter)

## Key Principles Applied
1. **Single Responsibility** – each module handles one business area.
2. **Dependency Inversion** – `Orders` depends on `Users`/`Catalog` contracts, not internals.
3. **Encapsulation** – module internals are hidden behind services.
4. **Explicit Composition Root** – all dependencies are wired in API startup.
5. **Domain Events** – order placement raises `OrderPlaced` event.

## Run (on machine with .NET 8 SDK)
```bash
cd sample-amazon-like-ecommerce/src/ECommerce.Api
dotnet run
```

Swagger: `https://localhost:5001/swagger` (or configured local URL)

## Example API Flow
1. `POST /api/users`
2. `GET /api/catalog/products`
3. `POST /api/orders`
4. `GET /api/orders?userId={id}`
5. `GET /api/events`

## Notes
- This sample prioritizes architecture clarity over production completeness.
- Replace in-memory stores with EF Core or another persistence layer as next step.
