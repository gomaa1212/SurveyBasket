namespace SurveyBasket.Api.Contracts.Polls
{
    public record CreatePollRequest
    {
        public int? Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public DateOnly StartsAt { get; set; }
        public DateOnly EndsAt { get; set; }
    }
}
