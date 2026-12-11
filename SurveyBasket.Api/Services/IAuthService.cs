using SurveyBasket.Api.Contracts.Authentication;

namespace SurveyBasket.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> GetTokenAsync(string email, string password, CancellationToken cancellationToken);
        Task<AuthResponse> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken);
        Task<bool> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken);
    }
}
