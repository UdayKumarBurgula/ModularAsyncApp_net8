using System.Net.Sockets;

namespace ModularAsyncApp.Billing.Infrastructure;

public sealed class RabbitMqWaiter : IHostedService
{
    private readonly IConfiguration _config;

    public RabbitMqWaiter(IConfiguration config) => _config = config;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        string host = _config["RabbitMq:Host"] ?? "localhost";
        int port = 5672;

        for (int attempt = 1; attempt <= 30; attempt++)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(host, port, cancellationToken);
                return; // RabbitMQ reachable
            }
            catch when (!cancellationToken.IsCancellationRequested)
            {
                await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
            }
        }

        throw new TimeoutException($"RabbitMQ not reachable at {host}:{port}");
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
