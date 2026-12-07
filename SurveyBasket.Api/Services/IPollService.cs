

using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Services
{
    public interface IPollService
    {
        Task<IEnumerable<Poll>> GetPollsAsync(CancellationToken cancellationToken);
        Task<Poll?> GetPollAsync(int id, CancellationToken cancellationToken);
        Task<Poll?> AddAsync(Poll poll, CancellationToken cancellationToken);
        Task<bool> UpdateAsync(Poll poll, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
        Task<bool> TooglePublishStatusAsync(int id, CancellationToken cancellation);
    }
}
