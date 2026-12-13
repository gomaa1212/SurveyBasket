using SurveyBasket.Api.Abstractions;

namespace SurveyBasket.Api.Errors
{
    public static class PollErrors
    {
        public static readonly Error NotFound = new Error("Poll Not Found", "The requested poll was not found.", StatusCodes.Status404NotFound);
        public static readonly Error CreationFailed = new Error("Poll Creation Failed", "The poll could not be created.", StatusCodes.Status400BadRequest);
        public static readonly Error DuplicatePollName = new Error("Duplicate Poll Name", "A poll with the same name already exists.", StatusCodes.Status409Conflict);
        public static readonly Error MisMatch = new Error("Poll Mismatch", "The poll id does not match the expected value.", StatusCodes.Status400BadRequest);
    }
}
