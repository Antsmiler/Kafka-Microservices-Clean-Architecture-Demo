# Inventory Service

Handles inventory reservation and compensation using EF Core, Inbox pattern, Kafka consumer/producer, and reliability patterns.

## Features
- Reservation logic for order items
- Inbox pattern for idempotent event processing
- Kafka integration with protobuf schemas
- OpenTelemetry tracing and Prometheus metrics
- Health checks and readiness gates

## Configuration
- See `appsettings.json` for connection strings and Kafka settings
- Docker Compose includes PostgreSQL for persistence

---
Next steps: Add domain models, Inbox entity, Kafka consumer/producer, and reservation logic.
