# Orders Service

Implements order placement, confirmation, and compensation using EF Core, Outbox pattern, Kafka producer/consumer, and Saga orchestration.

## Features
- Transactional Outbox for reliable event publishing
- Kafka integration with protobuf schemas
- Saga orchestration for order lifecycle
- OpenTelemetry tracing and Prometheus metrics
- Health checks and readiness gates

## Configuration
- See `appsettings.json` for connection strings and Kafka settings
- Docker Compose includes PostgreSQL for persistence

---
Next steps: Add domain models, Outbox entity, Kafka producer/consumer, and Saga logic.
