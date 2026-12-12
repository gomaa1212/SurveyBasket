using SurveyBasket.Api.Abstractions;

namespace SurveyBasket.Api.Errors
{
    public static class PollErrors
    {
        public static readonly Error NotFound = new Error("Poll Not Found", "The requested poll was not found.");
        public static readonly Error CreationFailed = new Error("Poll Creation Failed", "The poll could not be created.");
    }
}
