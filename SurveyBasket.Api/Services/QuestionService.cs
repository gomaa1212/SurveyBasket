using Mapster;
using Microsoft.EntityFrameworkCore;
using SurveyBasket.Api.Abstractions;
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
                return Result.Failure<QuestionResponse>(QuestionError.DuplicatePollName);
            }

            var question = request.Adapt<Question>();
            question.PollId = pollId;
            foreach(var answerContent in request.Answers)
            {
                question.Answers.Add(new Answer { Content = answerContent });
            }

            await _context.Questions.AddAsync(question,cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var questionResponse = question.Adapt<QuestionResponse>();

            return Result.Success<QuestionResponse>(questionResponse);

        }
    }
}
