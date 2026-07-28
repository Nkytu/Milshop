using Microsoft.Extensions.Logging;
using Milshop.Application.Interfaces;

namespace Milshop.Infrastructure.Services;

public class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string to, string subject, string body)
    {
        _logger.LogInformation("=== EMAIL SIMULADO ===");
        _logger.LogInformation("Para: {Email}", to);
        _logger.LogInformation("Assunto: {Subject}", subject);
        _logger.LogInformation("Corpo:\n{Body}", body);
        _logger.LogInformation("======================");
        return Task.CompletedTask;
    }
}
