using Mapster;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Answers;
using SurveyBasket.Api.Contracts.Questions;
using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Errors;
using SurveyBasket.Api.Persistence;

namespace SurveyBasket.Api.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly AppDbContext _context;
        public QuestionService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Result<IEnumerable<QuestionResponse>>> GetAllAsync(int pollId, CancellationToken cancellationToken)
        {
            var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken);
            if (!pollIsExist)
            {
                return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.NotFound);
            }

            var questionsResponse = await _context.Questions
                .Include(x => x.Answers)
                .Where(x => x.PollId == pollId)
                .AsNoTracking()
                //.Select(x => new QuestionResponse(
                //    x.Id, x.Content,
                //    x.Answers.Select(a => new AnswerResponse(a.Id, a.Content))))
                .ProjectToType<QuestionResponse>()
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<QuestionResponse>>(questionsResponse);

        }
        public async Task<Result<IEnumerable<QuestionResponse>>> GetAvailableAsync(int pollId, string userId, CancellationToken cancellationToken)
        {
            var isVoted = await _context.Votes.AnyAsync(x => x.UserId == userId && x.PollId == pollId, cancellationToken);
            if (isVoted)
                return Result.Failure<IEnumerable<QuestionResponse>>(VoteError.DuplicateVote);

            var pollISExists = await _context.Polls.AnyAsync(x => x.Id == pollId && x.IsPublished && x.StartsAt <= DateOnly.FromDateTime(DateTime.UtcNow) && x.EndsAt >= DateOnly.FromDateTime(DateTime.UtcNow), cancellationToken);
            if (!pollISExists)
                return Result.Failure<IEnumerable<QuestionResponse>>(PollErrors.NotFound);

            var questions = await _context.Questions
                .Where(x => x.PollId == pollId && x.IsActive)
                .Select(x => new QuestionResponse(
                    x.Id,
                    x.Content,
                    x.IsActive,
                    x.Answers.Where(a => a.IsActive)
                    .Select(a => new AnswerResponse(a.Id, a.Content, a.IsActive))))
                .ToListAsync(cancellationToken);

            return Result.Success<IEnumerable<QuestionResponse>>(questions);
                
        }
        public async Task<Result<QuestionResponse>> GetAsync(int pollId, int questionId, CancellationToken cancellationToken)
        {
            var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId, cancellationToken);
            if (!pollIsExist)
            {
                return Result.Failure<QuestionResponse>(PollErrors.NotFound);
            }

            var question = await _context.Questions
                .Include(x=>x.Answers)
                .FirstOrDefaultAsync(x => x.PollId == pollId && x.Id == questionId);

            if(question == null)
            {
                return Result.Failure<QuestionResponse>(QuestionError.NotFound);
            }

            var questionResponse = question.Adapt<QuestionResponse>();

            return Result.Success(questionResponse);
        }
        public async Task<Result<QuestionResponse>> AddAsync(int pollId, QuestionRequest request, CancellationToken cancellationToken)
        {
            var pollIsExist = await _context.Polls.AnyAsync(x => x.Id == pollId,cancellationToken);
            if(!pollIsExist)
            {
                return Result.Failure<QuestionResponse>(PollErrors.NotFound);
            }

            var questinIsExist = await _context.Questions.AnyAsync(x => x.Content == request.Content && x.PollId == pollId,cancellationToken);
            if(questinIsExist)
            {
                return Result.Failure<QuestionResponse>(QuestionError.DuplicateQuestionName);
            }

            var question = request.Adapt<Question>();
            question.PollId = pollId;
            
            await _context.Questions.AddAsync(question,cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var questionResponse = question.Adapt<QuestionResponse>();

            return Result.Success<QuestionResponse>(questionResponse);

        }

        public async Task<Result> ToggleStatusAsync(int pollId, int questionId, CancellationToken cancellationToken)
        {
            var question = await _context.Questions.SingleOrDefaultAsync(x => x.Id == questionId && x.PollId == pollId, cancellationToken);
            if(question == null)
            {
                return Result.Failure(QuestionError.NotFound);
            }
            question.IsActive = !question.IsActive;
            await _context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result> UpdateAsync(int pollId, int questionId, QuestionRequest request, CancellationToken cancellationToken)
        {
            var questionIsExist = await _context.Questions
                .AnyAsync(x => x.PollId == pollId
                    && x.Id != questionId
                    && x.Content == request.Content,cancellationToken);
                                                                         
            if (questionIsExist)
            {
                return Result.Failure(QuestionError.DuplicateQuestionName);
            }

            var question = await _context.Questions
                .Include(x => x.Answers)
                .SingleOrDefaultAsync(x => x.Id == questionId && x.PollId == pollId, cancellationToken);

            if(question == null)
            {
                return Result.Failure(QuestionError.NotFound);
            }
            question.Content = request.Content;

            //Current Answers
            var currentAnswers = question.Answers.Select(x => x.Content).ToList();
            var requestAnswers = request.Answers;

            var newAnswers = requestAnswers.Except(currentAnswers);

            //Add new answers
            foreach(var newAnswer in newAnswers)
            {
                question.Answers.Add(new Answer { Content = newAnswer });
            }
            //InActive 
            foreach(var answer in question.Answers)
            {
                answer.IsActive = requestAnswers.Contains(answer.Content);
            }
            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();

        }
    }
}
