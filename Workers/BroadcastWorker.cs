using System.Threading.Channels;
using Odelagi.Backend.Services;

namespace Odelagi.Backend.Workers;

public record BroadcastJob(string PhoneNumber, string Message);

// Singleton Channel Queue
public class BroadcastQueue
{
    private readonly Channel<BroadcastJob> _queue;

    public BroadcastQueue()
    {
        // Bounded channel to prevent extreme memory overload if queue backs up
        _queue = Channel.CreateBounded<BroadcastJob>(new BoundedChannelOptions(10000)
        {
            FullMode = BoundedChannelFullMode.Wait
        });
    }

    public async ValueTask QueueBroadcastAsync(string phone, string message)
    {
        await _queue.Writer.WriteAsync(new BroadcastJob(phone, message));
    }

    public IAsyncEnumerable<BroadcastJob> ReadAllAsync(CancellationToken cancellationToken)
    {
        return _queue.Reader.ReadAllAsync(cancellationToken);
    }
}

// Background Processor natively running apart from HTTP Threads
public class BroadcastWorker : BackgroundService
{
    private readonly BroadcastQueue _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BroadcastWorker> _logger;

    public BroadcastWorker(BroadcastQueue queue, IServiceProvider serviceProvider, ILogger<BroadcastWorker> logger)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 BroadcastWorker is running.");

        await foreach (var job in _queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                // Process each job utilizing a scoped DI container to retrieve WhatsApp service
                using var scope = _serviceProvider.CreateScope();
                var whatsappClient = scope.ServiceProvider.GetRequiredService<IWhatsAppClient>();

                await whatsappClient.SendMessageAsync(job.PhoneNumber, job.Message);
                
                // Add minor delay to simulate API limits and prevent rate limiting
                await Task.Delay(200, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing broadcast for {PhoneNumber}", job.PhoneNumber);
            }
        }
    }
}
