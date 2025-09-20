# Messaging Patterns

This document describes the core messaging patterns implemented across services:

## Outbox Pattern
- Ensures reliable event publishing from the database transaction.
- Outbox table stores pending events; background publisher reads and sends to Kafka.

## Inbox Pattern
- Ensures idempotent event consumption.
- Inbox table tracks processed event IDs to prevent duplicate handling.

## Idempotency
- Consumers check Inbox before processing events.
- Producers use unique event IDs for deduplication.

## Retry & DLQ
- Consumers retry failed events with exponential backoff.
- After max attempts, events are sent to a Dead Letter Queue (DLQ) topic.

## Poison Pill Handling
- Events causing repeated failures are marked and sent to DLQ.
- Admin UI allows replay or inspection of DLQ events.

## Implementation
- Each service implements Outbox/Inbox tables and background workers.
- Kafka topics for DLQ: `*-dlq` (e.g., `orders-dlq`, `inventory-dlq`, `billing-dlq`).
- Retry logic configurable via appsettings.

---
See service code for concrete implementations and configuration details.
