namespace SurveyBasket.Api.Contracts.Result
{
    public record VoteResponse(
        string VoterName,
        DateTime VoteDate,
        IEnumerable<QuestionAnswerResponse> SelectedAnswers
        );
}
