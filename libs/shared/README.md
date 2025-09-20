# Shared Library

This folder contains shared contracts, protobuf schemas, and common infrastructure for the event-driven microservices system.

## Protobuf Schemas
- `protos/order.proto`: Events for order lifecycle (placed, confirmed, compensated)
- `protos/inventory.proto`: Events for inventory reservation and compensation
- `protos/billing.proto`: Events for billing charged and compensation

## Usage
- Reference these schemas in each service for Kafka event serialization/deserialization.
- Use Schema Registry for compatibility checks.

---
Add common infrastructure code (logging, tracing, etc.) here as needed.
