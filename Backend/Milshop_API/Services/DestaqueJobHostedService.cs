using Milshop.Core.Services.Interface;

namespace Milshop.Api.Services;

public class DestaqueJobHostedService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<DestaqueJobHostedService> _logger;

    public DestaqueJobHostedService(
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration,
        ILogger<DestaqueJobHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervaloMinutos = _configuration.GetValue("Destaques:IntervaloMinutos", 60);
        var qtdDestaques = _configuration.GetValue("Destaques:Quantidade", 4);

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervaloMinutos));

        do
        {
            try
            {
                await ExecutarAsync(qtdDestaques, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Falha ao atualizar destaques automáticos");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ExecutarAsync(int qtdDestaques, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var useCase = scope.ServiceProvider.GetRequiredService<IAtualizarDestaquesUseCase>();

        await useCase.ExecutarAsync(qtdDestaques);
        _logger.LogInformation("Destaques automáticos atualizados");
    }
}
