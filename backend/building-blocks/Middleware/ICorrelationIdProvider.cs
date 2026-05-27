using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Middleware;

public interface ICorrelationIdProvider
{
    string GetCorrelationId();
}

public class HttpContextCorrelationIdProvider : ICorrelationIdProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private const string CorrelationIdHeader = "X-Correlation-ID";

    public HttpContextCorrelationIdProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetCorrelationId()
    {
        if (_httpContextAccessor.HttpContext?.Request.Headers.TryGetValue(CorrelationIdHeader, out var correlationId) == true)
        {
            return correlationId.ToString();
        }

        return _httpContextAccessor.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString();
    }
}
