using System.Security.Claims;

namespace BuildingBlocks.Security;

public interface ICurrentUser
{
    string? Id { get; }
    string? UserName { get; }
    string? Email { get; }
    string? BranchId { get; }
    bool IsAuthenticated { get; }
    IEnumerable<string> Roles { get; }
    bool HasPermission(string permission);
}

public interface IUserContext
{
    ICurrentUser User { get; }
    string? IpAddress { get; }
    string? UserAgent { get; }
}

public interface IPermissionContext
{
    Task<bool> HasPermissionAsync(string userId, string permission);
    Task<IEnumerable<string>> GetUserPermissionsAsync(string userId);
}
