# Architecture

The five applications run in separate containers. The [Kubernetes manifests](../k8s) use service DNS for application traffic within `micro`. The storefront connects to `catalog` and `orders` on Service port 80. Orders connects to `inventory` on port 80 and to `rabbitmq` over AMQP. The HTTP pods listen on port 8080. [Ingress](../k8s/07-ingress.yaml) can route to the storefront and the three APIs by hostname. RabbitMQ and the notification worker have no public route.

## Order creation

1. The MVC action fetches products from Catalog and renders an order form for each returned product. The form posts back to the MVC action, which sends the order to Orders.
2. [Orders](../OrdersService/Controllers/OrdersController.cs) calls Inventory's `POST /reserve` once per line item. Any non-success response returns HTTP 409 from Orders. Transport exceptions can propagate.
3. [Inventory](../InventoryService/Controllers/InventoryController.cs) rejects nonpositive quantities and insufficient stock, then subtracts the quantity from the in-process dictionary. New catalog products have no corresponding stock provisioning flow.
4. Orders generates an ID and awaits publication of [`Contracts.OrderCreated`](../Contracts/Class1.cs) before returning a created status in an HTTP 200 response.
5. The [worker](../NotificationService/Program.cs) registers `OrderCreatedConsumer`, calls `ConfigureEndpoints` and logs the ID when its handler runs. The shared assembly supplies the same event type to both applications. Queue creation, broker delivery and handler execution require a runtime check.

A later line item can fail after earlier deductions. Broker failures after reservation also leave deductions in place. There is no rollback, idempotency key, outbox, order store or stock synchronization across replicas. Use synthetic customer data because the Orders service logs customer values.
