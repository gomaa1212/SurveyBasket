

using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Polls;
using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Services
{
    public interface IPollService
    {
        Task<IEnumerable<PollResponse>> GetPollsAsync(CancellationToken cancellationToken);
        Task<IEnumerable<PollResponse>> GetCurrentPollsAsync(CancellationToken cancellationToken);
        Task<Result<PollResponse>> GetPollAsync(int id, CancellationToken cancellationToken);
        Task<Result<PollResponse>> AddAsync(CreatePollRequest pollRequest, CancellationToken cancellationToken);
        Task<Result> UpdateAsync(int id,CreatePollRequest pollRequest, CancellationToken cancellationToken);
        Task<Result> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<Result> TogglePublishStatusAsync(int id, CancellationToken cancellation);
    }
}
