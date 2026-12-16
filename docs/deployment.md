# Deployment guide

Use the repository root for these PowerShell examples. The procedure assumes a local Kubernetes context and Linux container images. Host-side development uses the .NET 9 SDK. A first image build needs access to its base images and NuGet dependencies.

## Build the images

~~~powershell
$images = @{
    CatalogService = 'catalog-service:1.0'
    InventoryService = 'inventory-service:1.0'
    OrdersService = 'orders-service:1.0'
    NotificationService = 'notification-service:1.0'
    WebApp = 'webapp-service:1.0'
}
foreach ($service in $images.Keys) {
    docker build -f "$service/Dockerfile" -t $images[$service] .
    if ($LASTEXITCODE -ne 0) { throw "Image build failed for $service" }
}
~~~

Make the tags available to every schedulable node before applying workloads. A kind cluster uses `kind load docker-image` for local images. Other distributions have their own image-import mechanism. For a registry-backed cluster, push to your registry and update the five manifest image references. The example uses `IfNotPresent`, so choose a new tag when rebuilding a deployed image.

## Configure and deploy

Copy the [example env file](../.env.example) to `.env` and set nonempty `RABBITMQ_USERNAME` and `RABBITMQ_PASSWORD` values. Use a dedicated account. The broker and both AMQP clients read the same Secret. The default RabbitMQ account is restricted to loopback by default. [RabbitMQ access control](https://www.rabbitmq.com/docs/access-control)

~~~powershell
kubectl config current-context
kubectl apply -f k8s/00-namespace.yaml
kubectl -n micro create secret generic rabbitmq-credentials --from-env-file=.env
kubectl apply -f k8s/
kubectl -n micro get pods,svc,ingress
kubectl -n micro port-forward service/webapp 8080:80
~~~

Open `http://localhost:8080`. Submit a synthetic order, then inspect `kubectl -n micro logs deployment/orders` and `kubectl -n micro logs deployment/notification` in another terminal. Compare order IDs and check Inventory's stock through its Service if investigating reservation behavior. If the broker was already initialized, changing bootstrap environment variables alone may not rotate its existing account.

For host-based routing, choose a supported controller and set the Ingress class if needed. The manifest preserves the original `nginx` class, and the community Ingress NGINX controller was retired in March 2026. Resolve `micro.localhost` and the three API hostnames to your local ingress address. The port-forward route remains available for an isolated demo. [Kubernetes retirement statement](https://kubernetes.io/blog/2026/01/29/ingress-nginx-statement/)

## Configuration

| Setting | Consumer | Purpose |
| --- | --- | --- |
| `CATALOG_URL` / `ORDERS_URL` | WebApp | Catalog and Orders base URLs |
| `INVENTORY_URL` | Orders | Inventory base URL |
| `RABBITMQ_HOST` | Orders, Notification | Broker DNS name |
| `RABBITMQ_USERNAME` / `RABBITMQ_PASSWORD` | Orders, Notification | Required credentials, mapped to RabbitMQ bootstrap variables |

For a host-only service check, use `dotnet run --project CatalogService --launch-profile http` and open `http://localhost:5046/products`. Running the complete application outside Kubernetes requires overriding service addresses and running a local broker. This demo uses plaintext HTTP/AMQP, a single broker and process-local state. Use an isolated environment with synthetic data.
