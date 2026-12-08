# ComplianceService Domain Model

This project holds the core models of `ComplianceService`. It has no dependencies on any other project in the solution: Repository, Service and Web all depend on Domain, never the other way round.

<img width="992" height="732" alt="ColdChain-ER-Diagram" src="https://github.com/user-attachments/assets/2fbcf2f3-b0c6-409f-a071-172d556de769" />


## Overview

A **Shipment** moves temperature-sensitive goods from a source to a destination. It carries one or more **Batches**, and each batch holds individual **Items**. Every batch defines the safe temperature and humidity range for its contents.

While the shipment is in transit, sensors inside the container send **SensorReadings**. When a reading falls outside a batch's safe range, a **Violation** is recorded.

## Entities

### Shipment

A single journey of goods from one place to another.

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| StartDate | DateTime | When the shipment departed |
| EndDate | DateTime? | Empty while the shipment is still in transit |
| Source | string | Where the shipment started |
| Destination | string | Where the shipment is going |

### Batch

A group of items within a shipment that share the same storage requirements.

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| ShipmentId | Guid | Foreign key to Shipment |
| MinTemperature | double | Lowest safe temperature (°C) |
| MaxTemperature | double | Highest safe temperature (°C) |
| MinHumidity | double | Lowest safe humidity (%) |
| MaxHumidity | double | Highest safe humidity (%) |

In code, each min/max pair is represented by a range type (`TemperatureRange` and `HumidityRange`).

### Item

A single physical item, such as one vial, belonging to a batch.

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| BatchId | Guid | Foreign key to Batch |
| Name | string | What the item is |

### SensorReading

One measurement sent by a sensor in the container at a single moment.

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| ShipmentId | Guid | Foreign key to Shipment |
| SensorId | string | Which sensor sent the reading |
| Timestamp | DateTime | When the reading was taken |
| Temperature | double | Measured temperature (°C) |
| Humidity | double | Measured humidity (%) |

### Violation

A record that a reading broke a batch's safe range.

| Field | Type | Notes |
|---|---|---|
| Id | Guid | Primary key |
| ShipmentId | Guid | Foreign key to Shipment |
| BatchId | Guid | Foreign key to the batch whose range was broken |
| SensorReadingId | Guid | Foreign key to the reading that caused it |
| Type | ViolationType | Temperature or Humidity |
| Direction | ViolationDirection | High or Low |
| MeasuredValue | double | The value the sensor reported |
| Limit | double | The limit that was broken |
| Timestamp | DateTime | When it happened (copied from the reading) |

## Enums

- **ViolationType**: `Temperature`, `Humidity`
- **ViolationDirection**: `High`, `Low`

## Relationships

- One **Shipment** has many **Batches**
- One **Batch** has many **Items**
- One **Shipment** has many **SensorReadings**
- One **Shipment**, **Batch** and **SensorReading** can each have many **Violations**

## Business Rules

- A range's minimum must not be greater than its maximum.
- All batches in a shipment travel in the same container, so they feel the same temperature. Their ranges must overlap: the shipment's effective safe range runs from the highest minimum to the lowest maximum. A batch whose range doesn't overlap with the others can't be added to the shipment.
- A reading outside a batch's range creates one violation per broken limit.

## Possible Improvements

- A `Sensor` entity, so sensors can be reused across shipments
- Location on each reading
- Duration-based violations, where a brief spike is tolerated but staying out of range for a set time is not
