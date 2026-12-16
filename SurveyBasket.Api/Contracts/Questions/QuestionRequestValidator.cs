using FluentValidation;
using Microsoft.AspNetCore.Identity;
using SurveyBasket.Api.Persistence.EntitiesConfigurations;

namespace SurveyBasket.Api.Contracts.Questions
{
    public class QuestionRequestValidator : AbstractValidator<QuestionRequest>
    {
        public QuestionRequestValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.")
                .MaximumLength(500).WithMessage("Content must not exceed 500 characters.");

            RuleFor(x => x.Answers)
                .NotEmpty().WithMessage("At least one answer is required.")
                .Must(answers => answers.All(answer => !string.IsNullOrWhiteSpace(answer)))
                .WithMessage("Answers cannot contain empty or whitespace values.");
                
            RuleFor(x => x.Answers)
                .Must(answers => answers.Distinct().Count() == answers.Count)
                .WithMessage("Answers must be unique.");
        }
    }
}
