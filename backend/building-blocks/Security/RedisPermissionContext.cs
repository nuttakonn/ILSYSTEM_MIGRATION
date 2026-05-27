using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using StackExchange.Redis;

namespace BuildingBlocks.Security;

public class RedisPermissionContext : IPermissionContext
{
    private readonly IDistributedCache _cache;

    public RedisPermissionContext(IDistributedCache cache)
    {
        _cache = cache;
    }

    public async Task<bool> HasPermissionAsync(string userId, string permission)
    {
        var permissions = await GetUserPermissionsAsync(userId);
        return permissions.Contains(permission);
    }

    public async Task<IEnumerable<string>> GetUserPermissionsAsync(string userId)
    {
        var cacheKey = $"user_permissions:{userId}";
        var cachedPermissions = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedPermissions))
        {
            return JsonSerializer.Deserialize<IEnumerable<string>>(cachedPermissions) ?? Array.Empty<string>();
        }

        // In a real scenario, if cache is empty, we would publish an event or make a gRPC call 
        // to IdentityService to re-hydrate the cache. 
        // For Epic 2 foundation, we return empty if not found.
        return Array.Empty<string>();
    }
}
