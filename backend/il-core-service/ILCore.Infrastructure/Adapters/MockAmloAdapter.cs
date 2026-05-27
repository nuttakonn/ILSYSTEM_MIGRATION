using System.Threading;
using System.Threading.Tasks;
using BuildingBlocks.Integrations;
using BuildingBlocks.Middleware;
using Microsoft.Extensions.Logging;

namespace ILCore.Infrastructure.Adapters;

public class MockAmloAdapter : IAmloService
{
    private readonly ILogger<MockAmloAdapter> _logger;
    private readonly ICorrelationIdProvider _correlationIdProvider;

    public MockAmloAdapter(ILogger<MockAmloAdapter> logger, ICorrelationIdProvider correlationIdProvider)
    {
        _logger = logger;
        _correlationIdProvider = correlationIdProvider;
    }

    public Task<AmloResult> CheckPersonAsync(string citizenId, CancellationToken ct = default)
    {
        var correlationId = _correlationIdProvider.GetCorrelationId();
        _logger.LogInformation("[AMLO] Checking blacklist for CitizenId: {CitizenId}. CorrelationId: {CorrelationId}", 
            citizenId, correlationId);

        // Mock validation: block if CitizenId starts with '999'
        if (citizenId.StartsWith("999"))
        {
            _logger.LogWarning("[AMLO] Blacklist hit detected for CitizenId: {CitizenId}. CorrelationId: {CorrelationId}", 
                citizenId, correlationId);
            return Task.FromResult(new AmloResult(true, "Mock: Person is on the AMLO blacklist."));
        }
        
        _logger.LogInformation("[AMLO] Check clear for CitizenId: {CitizenId}. CorrelationId: {CorrelationId}", 
            citizenId, correlationId);
        return Task.FromResult(new AmloResult(false, null));
    }
}
