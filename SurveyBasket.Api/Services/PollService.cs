using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace SurveyBasket.Api.Services
{
    public class PollService : IPollService
    {
        private readonly AppDbContext _context;
        public PollService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Poll?> AddAsync(Poll poll, CancellationToken cancellationToken)
        {
            await _context.Polls.AddAsync(poll, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return poll;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var poll = await _context.Polls.FindAsync(id, cancellationToken);
            if (poll != null)
            {
                _context.Polls.Remove(poll);
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }

        public async Task<Poll?> GetPollAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Polls.FindAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Poll>> GetPollsAsync(CancellationToken cancellationToken)
        {
            return await _context.Polls.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task<bool> TogglePublishStatusAsync(int id, CancellationToken cancellation)
        {
            var poll = await _context.Polls.FindAsync(id, cancellation);
            if (poll == null)
            {
                return false;
            }
            if(poll.IsPublished)
            {
                poll.IsPublished = false;
            }
            else
            {
                poll.IsPublished = true;
            }
            await _context.SaveChangesAsync(cancellation);
            return true;
        }

        public async Task<bool> UpdateAsync(Poll poll, CancellationToken cancellationToken)
        {
            var existingPoll = await _context.Polls.FindAsync(poll.Id, cancellationToken);
            if (existingPoll != null)
            {
                existingPoll.Title = poll.Title;
                existingPoll.Summary = poll.Summary;
                existingPoll.StartsAt = poll.StartsAt;
                existingPoll.EndsAt = poll.EndsAt;
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            return false;
        }
    }
}
