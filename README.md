# Kafka Microservices Clean Architecture Demo

## Overview
Enterprise-ready event-driven system with Orders, Inventory, and Billing microservices, Kafka messaging, protobuf contracts, observability, and admin UI.

## Architecture
```
sequenceDiagram
    participant UI
    participant Orders
    participant Inventory
    participant Billing
    participant Kafka
    UI->>Orders: Place Order
    Orders->>Kafka: OrderPlaced
    Kafka->>Inventory: OrderPlaced
    Inventory->>Kafka: InventoryReserved
    Kafka->>Billing: InventoryReserved
    Billing->>Kafka: BillingCharged
    Kafka->>Orders: BillingCharged
    Orders->>Kafka: OrderConfirmed
    Kafka->>UI: OrderConfirmed
    alt Compensation
      Orders->>Kafka: OrderCompensated
      Kafka->>UI: OrderCompensated
    end
```

## Operational Runbook
- `docker compose up` in `/deploy/docker-compose` brings up all infra and services.
- Access Grafana at `http://localhost:3000` (default user/pass: admin/admin).
- Access Jaeger at `http://localhost:16686` for traces.
- Admin UI at `http://localhost:3001` for order flows and DLQ replay.
- Health endpoints: `/health`, `/ready` on each service.

## Troubleshooting
- Check service logs for errors.
- Verify Kafka, Schema Registry, and DB containers are running.
- Use Grafana and Jaeger for metrics and traces.
- Replay DLQ events via Admin UI if needed.

## Screenshots
- ![Grafana Dashboard](docs/grafana-screenshot.png)
- ![Jaeger Traces](docs/jaeger-screenshot.png)

## Mermaid Diagrams
- See above for sequence diagram.

---
For more details, see service READMEs and `/libs/shared` for contracts.
