using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Authentication
{
    public interface IJWTProvider
    {
        (string token, int expiresIn) GenerateToken(AppUser user);
        string? ValidateToken(string token);
    }
}
