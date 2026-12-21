using Mapster;
using SurveyBasket.Api.Contracts.Answers;
using SurveyBasket.Api.Contracts.Polls;
using SurveyBasket.Api.Contracts.Questions;
using SurveyBasket.Api.Contracts.Result;
using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreatePollRequest, Poll>();


            config.NewConfig<Poll, PollResponse>()
                .Map(dest => dest.CreatedBy, src => src.CreatedBy!.FirstName + " " + src.CreatedBy!.LastName)
                .Map(dest => dest.UpdatedBy, src => src.UpdatedBy != null ? src.UpdatedBy.FirstName + " " + src.UpdatedBy.LastName : null);

            config.NewConfig<QuestionRequest, Question>()
                .Map(dest => dest.Answers, src => src.Answers.Select(answer => new Answer { Content = answer }));

            
                




        }
    }
}
