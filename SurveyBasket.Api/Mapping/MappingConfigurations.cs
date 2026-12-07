using Mapster;
using SurveyBasket.Api.Contracts.Requests;
using SurveyBasket.Api.Contracts.Responses;
using SurveyBasket.Api.Entities;

namespace SurveyBasket.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreatePollRequest, Poll>();


            config.NewConfig<Poll, PollResponse>();
                


        }
    }
}
