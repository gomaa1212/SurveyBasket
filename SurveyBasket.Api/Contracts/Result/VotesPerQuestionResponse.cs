namespace SurveyBasket.Api.Contracts.Result
{
    public record VotesPerQuestionResponse(
        string Question,
        IEnumerable<VotesPerAnswerResponse> SelectedAnswers);
}
