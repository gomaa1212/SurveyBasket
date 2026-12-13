
using SurveyBasket.Api.Abstractions;

namespace SurveyBasket.Api.Errors
{
    public static class UserErrors
    {
        public static readonly Error InvalidCredentials = new Error("Invalid Credentials", "Invalid email or password or refresh token.", StatusCodes.Status401Unauthorized);
    }
}
