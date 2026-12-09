namespace Server.Services;

// Quét định kỳ để dọn đơn quá hạn (BR-20) ngay cả khi không có request mới từ Device/App.
public class OrderSweepHostedService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OrderSweepHostedService> _log;

    public OrderSweepHostedService(IServiceScopeFactory scopeFactory, ILogger<OrderSweepHostedService> log)
    {
        _scopeFactory = scopeFactory;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken)) break;

                using var scope = _scopeFactory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<OrderService>().SweepStaleOrdersAsync();
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Lỗi khi chạy quét đơn quá hạn định kỳ");
            }
        }
    }
}
