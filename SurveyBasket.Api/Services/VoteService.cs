using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Questions;
using SurveyBasket.Api.Contracts.Votes;
using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Errors;
using SurveyBasket.Api.Persistence;
using System.Collections.ObjectModel;

namespace SurveyBasket.Api.Services
{
    public class VoteService : IVoteService
    {
        private readonly AppDbContext _context;
        public VoteService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Result> AddAsync(int pollId, string userId, VoteRequest request, CancellationToken cancellationToken)
        {
            var isVoted = await _context.Votes.AnyAsync(x => x.PollId == pollId && x.UserId == userId, cancellationToken);
            if (isVoted)
                return Result.Failure(VoteError.DuplicateVote);

            var pollISExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);
            if (!pollISExists)
                return Result.Failure(PollErrors.NotFound);


            var availableQuestions = await _context.Questions
                .Where(x => x.PollId == pollId && x.IsActive)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            var isValid = true;
            foreach(var q in request.VoteAnswers)
            {
                isValid = availableQuestions.Contains(q.QuestionId);
            }

            if (!isValid)
                return Result.Failure(VoteError.InvalidQuestions);
            

            var voteAnswers = new Collection<VoteAnswer>();
            foreach (var answer in request.VoteAnswers)
            {
                voteAnswers.Add(new VoteAnswer()
                {
                    QuestionId = answer.QuestionId,
                    AnswerId = answer.AnswerId
                });
            }

            var vote = new Vote()
            {
                PollId = pollId,
                UserId = userId,
                VoteAnswers = voteAnswers
            };

            await _context.Votes.AddAsync(vote, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
