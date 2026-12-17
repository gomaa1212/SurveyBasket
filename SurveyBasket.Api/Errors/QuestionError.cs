using SurveyBasket.Api.Abstractions;

namespace SurveyBasket.Api.Errors
{
    public static class QuestionError
    {
        public static readonly Error NotFound = new Error("Question Not Found", "The requested Question was not found.", StatusCodes.Status404NotFound);
        public static readonly Error DuplicateQuestionName = new Error("Duplicate Question Content", "A Question with the same content already exists.", StatusCodes.Status409Conflict);

    }
}
