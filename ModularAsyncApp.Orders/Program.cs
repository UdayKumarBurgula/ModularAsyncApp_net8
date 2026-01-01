using MassTransit;
using ModularAsyncApp.Contracts;
using ModularAsyncApp.Orders.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHostedService<RabbitMqWaiter>();

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.UsingRabbitMq((context, cfg) =>
    {
        string host = builder.Configuration["RabbitMq:Host"] ?? "localhost";
        string vhost = builder.Configuration["RabbitMq:VirtualHost"] ?? "/";
        string user = builder.Configuration["RabbitMq:Username"] ?? "guest";
        string pass = builder.Configuration["RabbitMq:Password"] ?? "guest";

        cfg.Host(host, vhost, h =>
        {
            h.Username(user);
            h.Password(pass);
        });

        // optional: publish topology tuning, retry, etc.
        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");

app.MapPost("/orders/submit", async (decimal amount, IPublishEndpoint publish) =>
{
    var msg = new OrderSubmitted(
        OrderId: Guid.NewGuid(),
        Amount: amount,
        SubmittedAtUtc: DateTime.UtcNow
    );

    await publish.Publish(msg);

    return Results.Accepted($"/orders/{msg.OrderId}", msg);
});



app.Run();
