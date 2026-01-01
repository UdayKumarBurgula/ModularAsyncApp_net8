
Create the solution + projects
------------------------------

mkdir ModularAsyncApp
cd ModularAsyncApp

dotnet new sln -n ModularAsyncApp

# Shared message contracts (recommended: separate project)
dotnet new classlib -n ModularAsyncApp.Contracts

# Two “modules” as separate services (could also be separate classlibs inside one host)
dotnet new webapi -n ModularAsyncApp.Orders
dotnet new webapi -n ModularAsyncApp.Billing

dotnet sln add ModularAsyncApp.Contracts/ModularAsyncApp.Contracts.csproj
dotnet sln add ModularAsyncApp.Orders/ModularAsyncApp.Orders.csproj
dotnet sln add ModularAsyncApp.Billing/ModularAsyncApp.Billing.csproj

dotnet add ModularAsyncApp.Orders reference ModularAsyncApp.Contracts
dotnet add ModularAsyncApp.Billing reference ModularAsyncApp.Contracts

Install MassTransit NuGet packages
------------------------------------

dotnet add ModularAsyncApp.Orders package MassTransit
dotnet add ModularAsyncApp.Orders package MassTransit.RabbitMQ

dotnet add ModularAsyncApp.Billing package MassTransit
dotnet add ModularAsyncApp.Billing package MassTransit.RabbitMQ

error:
error: Package 'MassTransit' is incompatible with 'all' frameworks in project 
ModularAsyncApp\ModularAsyncApp.Orders\ModularAsyncApp.Orders.csproj'.

dotnet add ModularAsyncApp/ModularAsyncApp.Orders package MassTransit --version 8.5.7
dotnet add ModularAsyncApp/ModularAsyncApp.Orders package MassTransit.RabbitMQ --version 8.5.7


dotnet add ModularAsyncApp/ModularAsyncApp.Billing package MassTransit --version 8.5.7
dotnet add ModularAsyncApp/ModularAsyncApp.Billing package MassTransit.RabbitMQ --version 8.5.7

Running the application
----------------------------

run multiple startup projects: ModularAsyncApp.Billing and ModularAsyncApp.Orders

ModularAsyncApp>curl -X POST "https://localhost:7292/orders/submit?amount=123.45"

Understanding the architecture:
--------------------------------
RabbitMQ is the "message broker" — think of it as a post office.

What RabbitMQ does in your system
Receives messages from Orders
Stores them safely in queues
Delivers them to Billing
Retries delivery if Billing is temporarily unavailable
Decouples the two services completely.

In your example
------------------------
When Orders publishes:

code: await publish.Publish(new OrderSubmitted(...));

RabbitMQ receives the message, stores it durably, and routes it to the Billing service.

Role of MassTransit (the messaging framework)
--------------------------------------------------

MassTransit is the abstraction layer — it is your messaging API.
You never talk to RabbitMQ directly.
What MassTransit does for you
Creates queues and exchanges automatically
Serializes / deserializes messages
Manages connections
Handles retries, failures, and acknowledgements
Integrates with ASP.NET Core DI and hosting
Gives you a clean, testable programming model


Short Summary:
-----------------------
MassTransit gives you a clean, safe way to write message-based code.
RabbitMQ guarantees those messages are delivered reliably between your services.

Mental model (simple)
-------------------------------
Orders  ──publish──▶  RabbitMQ  ──deliver──▶  Billing
          (event)         ▲
                           │
                    Durable storage

MassTransit is how you talk, RabbitMQ is where messages live.