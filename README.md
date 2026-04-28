# .NET Outbox RabbitMQ Sample

A practical .NET 10 Web API sample that demonstrates the Outbox Pattern with PostgreSQL, EF Core, RabbitMQ, Docker Compose, and a `BackgroundService`.

This project demonstrates how to avoid losing integration events when a database transaction succeeds but message publishing fails.

## 1. What is this project?

This repository contains a small order API. When a client creates an order, the API stores both the `Order` and an `OutboxMessage` in the same PostgreSQL transaction. A background worker later reads unprocessed outbox rows and publishes them to RabbitMQ.

The sample is intentionally simple: no company-specific domain, no banking-specific code, and no heavy framework abstractions.

## 2. What problem does the Outbox Pattern solve?

In distributed systems, a common bug appears when a service saves data successfully but fails before publishing the related integration event.

Example:

1. The API inserts an order into the database.
2. The database transaction commits.
3. RabbitMQ is temporarily unavailable.
4. The event is never published.

The Outbox Pattern avoids this by storing the integration event in the same database transaction as the business data. Publishing happens asynchronously afterward. If RabbitMQ is down, the message remains in the database and can be retried.

## 3. Architecture

```mermaid
flowchart LR
    Client --> API
    API --> PostgreSQL["PostgreSQL Orders + OutboxMessages"]
    PostgreSQL --> Worker["Background Worker"]
    Worker --> RabbitMQ
```

## 4. Tech Stack

- .NET 10 Web API
- C#
- EF Core 10
- PostgreSQL
- RabbitMQ
- Docker Compose
- BackgroundService
- Swagger/OpenAPI

> .NET 10 SDK is required.

## 5. Project Structure

```text
dotnet-outbox-rabbitmq-sample/
  src/
    OutboxSample.Api/
      Controllers/
      Data/
      Entities/
      Events/
      Messaging/
      Workers/
      Options/
      Contracts/
      Migrations/
      Program.cs
      appsettings.json
      appsettings.Development.json
  docker-compose.yml
  README.md
  .gitignore
```

## 6. How to Run

Start PostgreSQL and RabbitMQ:

```bash
docker compose up -d
```

Run the API:

```bash
dotnet run --project src/OutboxSample.Api/OutboxSample.Api.csproj
```

Open Swagger:

```text
http://localhost:5000/swagger
```

If the app chooses another port, use the URL printed by `dotnet run` and append `/swagger`.

The API applies the included EF Core migration on startup for local demo convenience. If you prefer manual migrations, disable the migration block in `Program.cs` and run:

```bash
dotnet ef database update --project src/OutboxSample.Api/OutboxSample.Api.csproj
```

RabbitMQ Management UI:

```text
http://localhost:15672
```

Default login:

```text
guest / guest
```

## 7. API Endpoints

### Create Order

```http
POST /api/orders
Content-Type: application/json
```

```json
{
  "customerNo": "10001",
  "amount": 1250.75
}
```

Creates an order and an outbox message in one EF Core transaction.

### Get Orders

```http
GET /api/orders
```

Returns all orders, newest first.

### Get Outbox Messages

```http
GET /api/outbox-messages
```

Returns all outbox messages, newest first.

### Health Check

```http
GET /health
```

## 8. Message Flow

1. Client calls `POST /api/orders`.
2. API starts an EF Core transaction.
3. API inserts an `Order`.
4. API creates an `OrderCreatedEvent`.
5. API serializes the event to JSON.
6. API inserts an `OutboxMessage` with `EventType = "OrderCreatedEvent"`.
7. API commits the transaction.
8. `OutboxPublisherWorker` runs every 5 seconds.
9. Worker reads up to 20 unprocessed outbox messages.
10. Worker publishes each message to RabbitMQ exchange `orders.exchange` with routing key `order.created`.
11. Worker sets `ProcessedOn` when publishing succeeds.

The publisher also declares and binds a durable demo queue named `orders.created.queue` so messages are visible in the RabbitMQ Management UI.

## 9. Database Tables

### Orders

- `Id`
- `CustomerNo`
- `Amount`
- `Status`
- `CreatedAt`

### OutboxMessages

- `Id`
- `EventType`
- `Payload`
- `OccurredOn`
- `ProcessedOn`
- `RetryCount`
- `Error`
- `LastAttemptOn`

## 10. Retry Behavior

The worker only reads rows where `ProcessedOn` is `null`.

On successful publish:

- `ProcessedOn` is set to `DateTime.UtcNow`
- `LastAttemptOn` is set
- `Error` is cleared

On failed publish:

- `RetryCount` is incremented
- `Error` stores the exception message
- `LastAttemptOn` is set

One failed message does not crash the worker or stop the rest of the batch.

## 11. Future Improvements

- Inbox Pattern
- Dead-letter queue
- OpenTelemetry
- Integration tests
- MassTransit version
- Idempotency
- Grafana dashboard

## 12. License

This sample is provided under the MIT License. See [LICENSE](LICENSE).

## Configuration

The default connection string and RabbitMQ credentials are intended for local development with Docker Compose only. Do not use these values in production.