# MicroShop Microservices

A .NET 8 e-commerce microservices learning project.

## Current starter

- YARP API Gateway
- Catalog API (EF Core + SQL Server)
- Orders API (EF Core + SQL Server)
- RabbitMQ OrderCreated event publishing
- Docker Compose for local infrastructure
- GitHub Actions build workflow

**Scope honesty:** Inventory reservation, Payment, Identity/JWT, outbox/inbox reliability, Saga compensation, Redis, OpenTelemetry dashboards and automated tests are roadmap work—not implemented yet. The Orders API currently publishes after saving the order, so it has a known database/broker dual-write gap. Orders remain Pending when publishing fails.

## Run

Requirements: .NET 8 SDK and Docker Compose v2.

```bash
docker compose up --build
```

Gateway: http://localhost:8080  
Catalog: http://localhost:8080/catalog/products  
Orders: http://localhost:8080/orders  
RabbitMQ UI: http://localhost:15672 (guest/guest; development only)

## Sample requests

```http
POST /catalog/products
Content-Type: application/json

{"name":"Mechanical Keyboard","description":"Hot-swappable","price":3499.00,"stock":20}
```

```http
POST /orders
Content-Type: application/json

{"customerId":"customer-1001","productId":"00000000-0000-0000-0000-000000000001","quantity":2}
```

The order sample uses a clearly marked demo unit price. Production order flows must query authoritative pricing and reserve stock with an Inventory service before confirmation.

## Roadmap

1. Identity service, JWT and gateway authorization.
2. Inventory service with atomic stock reservation and idempotency.
3. Transactional Outbox/Inbox, retry and dead-letter queues.
4. Payment service and Saga orchestration/compensation.
5. Redis cache, Polly resilience and rate limiting.
6. OpenTelemetry, Serilog, Prometheus and Grafana.
7. Unit, integration and contract tests; database migrations.
8. Deployment manifests, secrets management and operational runbooks.

See [docs/architecture.md](docs/architecture.md) for design notes. Never use the sample credentials outside local development.
