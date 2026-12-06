
namespace SurveyBasket.Api.Contracts.Requests
{
    public record CreatePollRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;   
    }
}
