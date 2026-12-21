using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Services;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/Polls/{pollId}/[controller]")]
    [ApiController]
    [Authorize]
    public class ResultsController : ControllerBase
    {
        private readonly IResultService _resultService;
        public ResultsController(IResultService resultService)
        {
            _resultService = resultService;
        }
        [HttpGet]
        public async Task<IActionResult> GetPollVotes(int pollId,CancellationToken cancellationToken)
        {
            var result = await _resultService.GetPollVotesAsync(pollId, cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return Ok(result.Value());
        }
        [HttpGet("votes-per-day")]
        public async Task<IActionResult> GetVotesPerDay(int pollId, CancellationToken cancellationToken)
        {
            var result = await _resultService.GetVotesPerDayAsync(pollId, cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return Ok(result.Value());
        }
        [HttpGet("votes-per-question")]
        public async Task<IActionResult> GetVotesPerQuestion(int pollId, CancellationToken cancellationToken)
        {
            var result = await _resultService.GetVotesPerQuestionAsync(pollId, cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return Ok(result.Value());
        }
    }
}
