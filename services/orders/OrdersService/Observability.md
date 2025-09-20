# Observability for Orders Service

## OpenTelemetry Tracing
- Distributed tracing enabled via OpenTelemetry SDK.
- Jaeger exporter configured for trace collection.

## Prometheus Metrics
- Metrics exposed via Prometheus exporter.
- Service metrics: request count, error count, latency, Kafka events processed.

## Health Checks
- ASP.NET Core health checks for DB, Kafka broker, and readiness gates.
- `/health` and `/ready` endpoints for liveness/readiness probes.

## Configuration
- See `appsettings.json` for Jaeger and Prometheus endpoints.

---
Apply similar setup for Inventory and Billing services.
