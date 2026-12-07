using FluentValidation;
using SurveyBasket.Api.Contracts.Requests;

namespace SurveyBasket.Api.Contracts.Validations
{
    public class CreatePollRequestValidator : AbstractValidator<CreatePollRequest>
    {
        public CreatePollRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.Summary)
                .MaximumLength(500);

            RuleFor(x => x.StartsAt)
                .NotEmpty()
                .GreaterThan(DateOnly.FromDateTime(DateTime.Now))
                .WithMessage("Start date must be in the future.");

            RuleFor(x => x.EndsAt)
                .NotEmpty()
                .GreaterThan(x => x.StartsAt)
                .WithMessage("End date must be later than start date.");
        }
    }
}
