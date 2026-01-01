using MassTransit;
using ModularAsyncApp.Billing.Consumers;
using ModularAsyncApp.Billing.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHostedService<RabbitMqWaiter>();

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.AddConsumer<OrderSubmittedConsumer>();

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

        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddHealthChecks();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");

app.MapGet("/", () => "Billing module running.");




app.Run();
