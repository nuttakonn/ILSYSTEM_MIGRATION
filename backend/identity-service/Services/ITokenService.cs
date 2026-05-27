namespace Identity.API.Services;

public interface ITokenService
{
    string GenerateAccessToken(string userId, string username, string branchId, IEnumerable<string> roles);
    string GenerateRefreshToken();
}
