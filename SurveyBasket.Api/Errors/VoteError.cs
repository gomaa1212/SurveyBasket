using SurveyBasket.Api.Abstractions;

namespace SurveyBasket.Api.Errors
{
    public static class VoteError
    {
        public static readonly Error DuplicateVote = new Error("Vote.DuplicateVote", "This user is already vodet before", StatusCodes.Status409Conflict);
        public static readonly Error InvalidQuestions = new Error("Vote.InvalidQuestions", "Invalid Questions", StatusCodes.Status226IMUsed);
    }
}
