using Microsoft.AspNetCore.Identity;
using SurveyBasket.Api.Authentication;
using SurveyBasket.Api.Contracts.Authentication;
using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IJWTProvider _jwtProvider;
        public AuthService(UserManager<AppUser> userManager, IJWTProvider jwtProvider)
        {
            _userManager = userManager;
            _jwtProvider = jwtProvider;
        }

        public async Task<AuthResponse> GetTokenAsync(string email, string password, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return null!;

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

            if(!isPasswordValid)
                return null!;

            (string token,int expiresIn) = _jwtProvider.GenerateToken(user);

            return new AuthResponse(user.Id,user.FirstName,user.LastName,user.Email,token,expiresIn);
        }
    }
}
