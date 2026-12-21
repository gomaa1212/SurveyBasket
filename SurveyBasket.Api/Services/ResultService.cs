using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Questions;
using SurveyBasket.Api.Contracts.Result;
using SurveyBasket.Api.Errors;
using SurveyBasket.Api.Persistence;

namespace SurveyBasket.Api.Services
{
    public class ResultService : IResultService
    {
        private readonly AppDbContext _context;
        public ResultService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Result<PollVotesResponse>> GetPollVotesAsync(int pollId, CancellationToken cancellationToken)
        {
            var poll = await _context.Polls
                .Where(x => x.Id == pollId)
                .Select(x => new PollVotesResponse(
                    x.Title, x.Votes.Select(v => new VoteResponse(
                        v.User.FirstName + " " + v.User.LastName,
                        v.SubmittedOn,
                        v.VoteAnswers.Select(a => new QuestionAnswerResponse(
                            a.Question.Content,
                            a.Answer.Content))
                        ))
                    ))
                .SingleOrDefaultAsync(cancellationToken);

            if (poll == null)
                return Result.Failure<PollVotesResponse>(PollErrors.NotFound);

            return Result.Success<PollVotesResponse>(poll);

        }
        public async Task<Result<IEnumerable<VotesPerDayResponse>>> GetVotesPerDayAsync(int pollId,CancellationToken cancellationToken)
        {
            var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken);
            if (!pollIsExist)
            {
                return Result.Failure<IEnumerable<VotesPerDayResponse>>(PollErrors.NotFound);
            }

            var response = await _context.Votes.Where(x => x.PollId == pollId)
                .GroupBy(x => DateOnly.FromDateTime( x.SubmittedOn))
                .Select(x => new VotesPerDayResponse(x.Key, x.Count()))
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<VotesPerDayResponse>>(response);
        }
        public async Task<Result<IEnumerable<VotesPerQuestionResponse>>> GetVotesPerQuestionAsync(int pollId, CancellationToken cancellationToken)
        {
            var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken);
            if (!pollIsExist)
            {
                return Result.Failure<IEnumerable<VotesPerQuestionResponse>>(PollErrors.NotFound);
            }

            var response = await _context.VoteAnswers.Where(x => x.Vote.PollId == pollId)
                .Select(x => new VotesPerQuestionResponse(
                   x.Question.Content,
                   x.Question.VoteAnswers
                   .GroupBy(x => x.Answer.Content)
                   .Select(x => new VotesPerAnswerResponse(
                      x.Key, x.Count()))
                   ))
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<VotesPerQuestionResponse>>(response);

        }

    }
}
