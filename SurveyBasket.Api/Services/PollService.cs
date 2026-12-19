using Mapster;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Polls;
using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Errors;
using SurveyBasket.Api.Persistence;

namespace SurveyBasket.Api.Services
{
    public class PollService : IPollService
    {
        private readonly AppDbContext _context;
        public PollService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Result<PollResponse>> AddAsync(CreatePollRequest pollRequest, CancellationToken cancellationToken)
        {
            var isExistingPollName = await _context.Polls.AnyAsync(p => p.Title == pollRequest.Title, cancellationToken);
            if (isExistingPollName)
            {
                return Result.Failure<PollResponse>(PollErrors.DuplicatePollName);
            }

            var poll = pollRequest.Adapt<Poll>();
            await _context.Polls.AddAsync(poll, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            
            var createdPoll = await _context.Polls.Include(p => p.CreatedBy).Include(p => p.UpdatedBy).FirstOrDefaultAsync(p => p.Id == poll.Id, cancellationToken);

            if(createdPoll == null)
            {
                return Result.Failure<PollResponse>(PollErrors.CreationFailed);
            }
            var pollResponse = createdPoll.Adapt<PollResponse>();
            return Result.Success(pollResponse);
        }

        public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var poll = await _context.Polls.Include(p => p.CreatedBy).Include(p => p.UpdatedBy).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (poll != null)
            {
                _context.Polls.Remove(poll);
                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            return Result.Failure(PollErrors.NotFound);
        }

        public async Task<Result<PollResponse>> GetPollAsync(int id, CancellationToken cancellationToken)
        {
            var poll = await _context.Polls.Include(p => p.CreatedBy).Include(p => p.UpdatedBy).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            if (poll == null)
            {
                return Result.Failure<PollResponse>(PollErrors.NotFound);
            }
            return Result.Success(poll.Adapt<PollResponse>());
        }

        public async Task<IEnumerable<PollResponse>> GetPollsAsync(CancellationToken cancellationToken)
        {
            var polls = await _context.Polls.AsNoTracking().Include(p => p.CreatedBy).Include(p => p.UpdatedBy).ToListAsync(cancellationToken);
            var pollResponses = polls.Adapt<IEnumerable<PollResponse>>();
            return pollResponses;
        }
        public async Task<IEnumerable<PollResponse>> GetCurrentPollsAsync(CancellationToken cancellationToken)
        {
            var polls = await _context.Polls.AsNoTracking().Include(p => p.CreatedBy).Include(p => p.UpdatedBy)
                .Where(x => x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow))
                .ToListAsync(cancellationToken);

            var pollResponses = polls.Adapt<IEnumerable<PollResponse>>();
            return pollResponses;
        }


        public async Task<Result> TogglePublishStatusAsync(int id, CancellationToken cancellation)
        {
            var poll = await _context.Polls.FindAsync(id, cancellation);
            if (poll == null)
            {
                return Result.Failure(PollErrors.NotFound);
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
            return Result.Success();
        }

        public async Task<Result> UpdateAsync(int id,CreatePollRequest pollRequest, CancellationToken cancellationToken)
        {
            if(id != pollRequest.Id)
            {
                return Result.Failure(PollErrors.MisMatch);
            }

            var isExistingPollName = await _context.Polls.AnyAsync(p => p.Title == pollRequest.Title && p.Id != pollRequest.Id, cancellationToken);
            if (isExistingPollName)
            {
                return Result.Failure(PollErrors.DuplicatePollName);
            }

            var poll = pollRequest.Adapt<Poll>();

            var existingPoll = await _context.Polls.FindAsync(poll.Id, cancellationToken);
            if (existingPoll != null)
            {
                existingPoll.Title = poll.Title;
                existingPoll.Summary = poll.Summary;
                existingPoll.StartsAt = poll.StartsAt;
                existingPoll.EndsAt = poll.EndsAt;
                await _context.SaveChangesAsync(cancellationToken);
                return Result.Success();
            }
            return Result.Failure(PollErrors.NotFound);
        }
    }
}
