using Microsoft.AspNetCore.Identity;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Authentication;
using SurveyBasket.Api.Contracts.Authentication;
using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Errors;
using System.Security.Cryptography;

namespace SurveyBasket.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IJWTProvider _jwtProvider;
        private readonly int _refreshTokenExpirationDays = 14;
        public AuthService(UserManager<AppUser> userManager, IJWTProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }


        public async Task<Result<AuthResponse>> GetTokenAsync(string email, string password, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

            if(!isPasswordValid)
                return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

            (string token,int expiresIn) = _jwtProvider.GenerateToken(user);

            DateTime refreshTokenExpiresOn = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
            string refreshToken = GenerateRefreshToken();
            user.RefreshTokens.Add(new RefreshToken
            {
                Token = refreshToken,
                ExpiresOn = refreshTokenExpiresOn
            });
            await _userManager.UpdateAsync(user);

            var authResponse = new AuthResponse(user.Id, user.FirstName, user.LastName, user.Email, token, expiresIn, refreshToken, refreshTokenExpiresOn);

            return Result.Success<AuthResponse>(authResponse);
        }
     
        public async Task<Result<AuthResponse>> GetRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken)
        {
            var userId = _jwtProvider.ValidateToken(token);
            if(userId == null)
                return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
                return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

            var userRefreshToken = user.RefreshTokens.SingleOrDefault(rt => rt.Token == refreshToken && rt.IsActive);
            if(userRefreshToken == null)
                return Result.Failure<AuthResponse>(UserErrors.InvalidCredentials);

            userRefreshToken.RevokedOn = DateTime.UtcNow;

            (string newToken, int expiresIn) = _jwtProvider.GenerateToken(user);

            var newRefreshToken = GenerateRefreshToken();
            DateTime newRefreshTokenExpiresOn = DateTime.UtcNow.AddDays(_refreshTokenExpirationDays);
            user.RefreshTokens.Add(new RefreshToken
            {
                Token = newRefreshToken,
                ExpiresOn = newRefreshTokenExpiresOn
            });
            await _userManager.UpdateAsync(user);

            var authResponse = new AuthResponse(user.Id, user.FirstName, user.LastName, user.Email, newToken, expiresIn, newRefreshToken, newRefreshTokenExpiresOn);

            return Result.Success<AuthResponse>(authResponse);
        }
        public async Task<Result> RevokeRefreshTokenAsync(string token, string refreshToken, CancellationToken cancellationToken)
        {
            var userId = _jwtProvider.ValidateToken(token);
            if (userId == null)
                return Result.Failure(UserErrors.InvalidCredentials);

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Failure(UserErrors.InvalidCredentials);

            var userRefreshToken = user.RefreshTokens.SingleOrDefault(rt => rt.Token == refreshToken && rt.IsActive);
            if (userRefreshToken == null)
                return Result.Failure(UserErrors.InvalidCredentials);

            userRefreshToken.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            return Result.Success();
        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }
    }
}
