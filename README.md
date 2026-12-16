# Kubernetes-Based E-Commerce Microservices Architecture

![.NET 9](https://img.shields.io/badge/.NET-9-512BD4) ![MassTransit 8.5.7](https://img.shields.io/badge/MassTransit-8.5.7-207A74) ![RabbitMQ 3](https://img.shields.io/badge/RabbitMQ-3-DB610A) ![Kubernetes manifests](https://img.shields.io/badge/Kubernetes-manifests-326CE5)

A small e-commerce system that demonstrates how to split a storefront, catalog, inventory and order workflow across containers. Its main engineering objective is to combine synchronous stock reservation with asynchronous notification handling while keeping the consumer off the HTTP network.

![Architecture showing the storefront, APIs, Kubernetes Ingress and RabbitMQ event flow](assets/architecture.svg)

## Services

| Workload | Responsibility | Interface |
| --- | --- | --- |
| [WebApp](WebApp) | Browse catalog and submit orders from ASP.NET Core MVC | HTTP via `webapp` |
| [CatalogService](CatalogService) | List and create products in memory | `GET /products`, `POST /products` |
| [InventoryService](InventoryService) | Read and decrement in-memory stock | `GET /stock/{productId}`, `POST /reserve` |
| [OrdersService](OrdersService) | Reserve stock over REST and publish an order event | `POST /orders` |
| [NotificationService](NotificationService) | Consume `OrderCreated` and log the order ID | MassTransit over AMQP |
| RabbitMQ | Route published events to the worker queue | Internal AMQP on 5672 |

The MVC storefront reads Catalog over REST and sends order submissions to Orders. Orders reserves each item with Inventory, then publishes the shared [`OrderCreated` contract](Contracts/Class1.cs) with an order ID, customer and UTC timestamp. The consumer records receipt with structured logging. It does not send emails or other external notifications.

## Stack and repository layout

The solution contains five C# applications and a shared [Contracts](Contracts) project. ASP.NET Core 9 serves the HTTP workloads, MassTransit 8.5.7 integrates with RabbitMQ 3, and Serilog writes structured events to the console. Each application has a multi-stage Dockerfile that publishes from the .NET 9 SDK image into an ASP.NET Core runtime image. The [manifests](k8s) define the `micro` namespace, Deployments, ClusterIP Services, probes and host-based Ingress.

- [MicroKubeWork.sln](MicroKubeWork.sln) groups the applications and event contract.
- [docs/architecture.md](docs/architecture.md) covers the order lifecycle and failure handling.
- [docs/deployment.md](docs/deployment.md) covers image builds, local Kubernetes, Ingress and secrets.
- [assets](assets) contains the original SVG diagram and PNG thumbnail.

## Try it locally

Use Docker with Linux containers, a local Kubernetes cluster, and `kubectl` pointed at that cluster. A .NET 9 SDK is needed for host-side development. The [deployment guide](docs/deployment.md) shows how to build all five images, supply RabbitMQ credentials and apply the manifests. For a first check without an Ingress controller, forward the storefront's Service and open `http://localhost:8080`.

~~~powershell
kubectl -n micro port-forward service/webapp 8080:80
~~~

Copy [`.env.example`](.env.example) to `.env` and fill in a dedicated RabbitMQ username and password. The deployment guide uses that file to create the namespace-scoped Secret. Kubernetes Secret base64 representation is encoding. Restrict access and configure encryption at rest for environments that handle real data.

## Observability and validation

Catalog, Inventory and Orders expose `/health/live` and `/health/ready`. Their checks show that the HTTP process responds, with MassTransit's registered bus health potentially contributing to Orders. Inventory and Catalog do not have upstream dependency checks. The storefront and worker use structured console logs. The worker has no HTTP listener, Kubernetes Service or Ingress route.

**PASS** for offline configuration and publication checks. **STATIC REVIEW** for the order path, routes and consumer registration. **NOT RUN** for compilation, image builds, Kubernetes rollout and event delivery. See [Project status](PROJECT_STATUS.md).

## Limitations and future work

Catalog and stock reset on restart. Orders produces an ID and event without keeping an order history. Reservations can partially succeed before a later failure, and a publish error can occur after stock has changed. In-memory collections are not concurrency-safe. The broker has no persistent volume and the application has no authentication or TLS configuration. Keep the demo isolated.

Future work includes durable stock and order storage, atomic reservation or compensating actions, an outbox, dependency-aware probes, and migration from the retired community Ingress NGINX controller to a supported ingress implementation.

## License

[MIT](LICENSE) covers eligible original work by Shankar Tikaram. [Third-party notices](THIRD_PARTY_NOTICES.md) cover template code, frontend assets and referenced dependencies.
