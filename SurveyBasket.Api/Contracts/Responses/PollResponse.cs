namespace SurveyBasket.Api.Contracts.Responses
{
    public record PollResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public bool IsPublished { get; set; } = false;
        public DateOnly StartsAt { get; set; }
        public DateOnly EndsAt { get; set; }
    }
}
