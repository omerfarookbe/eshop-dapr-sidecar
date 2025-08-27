using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Dapr_eShop_Orders>("dapr-eshop-orders")
    .WithDaprSidecar(new DaprSidecarOptions { 
        AppId = "orders-api"
    });

builder.AddProject<Projects.Dapr_eShop_Checkout>("dapr-eshop-checkout")
    .WithDaprSidecar(new DaprSidecarOptions{
    AppId = "checkout-api"
    }); 

builder.Build().Run();
