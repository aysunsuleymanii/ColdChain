## Pharmaceutical Cold-Chain Logistics Platform

The system tracks temperature-sensitive medical shipments (vaccines, blood products, biologics) across multiple carriers, warehouses, and regulatory boundaries.
A missed temperature exceedance is not a bug. It is a compliance violation that invalidates an entire shipment and may require a regulatory incident report filed with health authorities.

## Problems Solved
### 1. Out of order event streams
Temperature exceedance events arrive from IoT sensors out of order. A reading timestamped 14:03 may arrive after a reading timestamped 14:07. We need event-time vs processing-time ordering — solved using Kafka Streams.

### 2. Multi-carrier saga with compensating transactions

A single shipment can be in transit across 3 carriers simultaneously. The saga spans 5 services:

- `ShipmentService` — owns the saga, orchestrates the workflow
- `CarrierService` — books and tracks third-party carriers
- `ComplianceService` — records violations, files regulatory reports
- `ColdChainMonitorService` — ingests and processes IoT sensor readings
- `NotificationService` — alerts stakeholders on critical events

### 3. The outbox pattern

If `ComplianceService` writes a violation record to its database but the Kafka publish fails, regulators never get notified. That is a lawsuit.

The outbox pattern solves this. Violation records and their Kafka messages are written in the same database transaction. A background relay polls the outbox table and publishes pending messages. The dual-write problem becomes impossible by design.


### 4. Idempotency

Sensor events retry on network failure. Processing a temperature spike message twice could trigger two regulatory reports for the same incident. Every consumer in this system must be idempotent — storing processed event IDs in Redis and checking before acting.
 
---

| Layer | What it introduces |
|---|---|
| REST API + EF Core | `ShipmentService` with Postgres, no messaging |
| Outbox pattern | `OutboxMessage` table + `BackgroundService` relay |
| MassTransit + RabbitMQ | Async messaging, service-to-service events |
| Saga (MassTransit) | `ShipmentSaga` with compensating transactions |
| Kafka + TimescaleDB | IoT sensor event pipeline, time-series storage |
| Redis idempotency | Deduplication keys for sensor event consumers |
| NotificationService | Stakeholder alerts, email/SMS integration |
 
---

