# Migration Path to Microservices

## Stage 1 - Modular Monolith
Keep all modules in one deployable while enforcing module boundaries and contracts.

## Stage 2 - Extract High-Load Modules
Start with Payments and Notifications when independent scaling is required.

## Stage 3 - Externalize Communication
Replace in-process interfaces/events with HTTP or gRPC and durable messaging.

## Stage 4 - Hybrid Architecture
Operate a core monolith for tightly-coupled flows while running extracted services independently.
