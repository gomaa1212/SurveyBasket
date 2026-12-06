using Mapster;
using SurveyBasket.Api.Contracts.Requests;
using SurveyBasket.Api.Contracts.Responses;
using SurveyBasket.Api.Models;

namespace SurveyBasket.Api.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreatePollRequest, Poll>()
                .Map(dest => dest.Title, src => src.Title)
                .Map(dest => dest.Description, src => src.Description);

            config.NewConfig<Poll, PollResponse>()
                .Map(dest => dest.Description, src => src.Description);


        }
    }
}
