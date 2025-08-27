# eShop Dapr Sidecar

A sample distributed eShop application demonstrating microservices architecture using .NET 9, Dapr sidecars, and .NET Aspire for service discovery, resilience, health checks, and observability.

## Solution Overview

This solution contains the following microservices:

- **Orders API** (`Dapr.eShop.Orders`): Handles order processing.
- **Checkout API** (`Dapr.eShop.Checkout`): Handles order creation and communicates with the Orders API via Dapr.
- **AppHost** (`Dapr.eShop.AppHost`): Orchestrates the distributed application and configures Dapr sidecars for each service.
- **ServiceDefaults** (`Dapr.eShop.ServiceDefaults`): Provides common service configuration for health checks, OpenTelemetry, and service discovery.

## Features

- .NET 9 microservices architecture
- Dapr sidecar integration for service invocation
- Service discovery and resilience via .NET Aspire
- Health checks and OpenTelemetry tracing/metrics
- Example endpoints for order creation and processing

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Dapr CLI](https://docs.dapr.io/getting-started/install-dapr-cli/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/)
- (Optional) Docker for containerized Dapr sidecars

## Getting Started

1. **Clone the repository:**

2. **Install Dapr:**
   Follow the [Dapr installation guide](https://docs.dapr.io/getting-started/install-dapr-cli/).

3. **Restore NuGet packages:**

4. **Run the distributed application:**
   You can start the solution from Visual Studio 2022 or use the command line:


This will launch both the Orders and Checkout APIs with Dapr sidecars.

## API Endpoints

- **Checkout API**
- `POST /create-order`
 - Creates a new order and invokes the Orders API via Dapr.

- **Orders API**
- `POST /process-order`
 - Processes an order and returns a confirmation.

## Health Checks

Health endpoints are available in development mode:
- `/health` — readiness
- `/alive` — liveness

## Observability

OpenTelemetry metrics and tracing are enabled by default. You can configure exporters via environment variables.

## Project Structure


## License

This project is licensed under the MIT License.

---

For more information on Dapr and .NET Aspire, see:
- [Dapr Documentation](https://docs.dapr.io/)
- [.NET Aspire](https://learn.microsoft.com/en-us/dotnet/aspire/overview/)
