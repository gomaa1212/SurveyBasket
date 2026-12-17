using SurveyBasket.Api.Contracts.Answers;

namespace SurveyBasket.Api.Contracts.Questions
{
    public record QuestionResponse(
        int Id,
        string Content,
        bool IsActive,
        IEnumerable<AnswerResponse> Answers
        );
    
}
