using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Votes;
using SurveyBasket.Api.Extensions;
using SurveyBasket.Api.Services;
using System.Security.Claims;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/polls/{pollId}/vote")]
    [ApiController]
    [Authorize]
    public class VotesController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        private readonly IVoteService _voteService;
        public VotesController(IQuestionService questionService,IVoteService voteService)
        {
            _questionService = questionService;
            _voteService = voteService;
        }
        [HttpGet]
        public async Task<IActionResult> Start(int pollId, CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            var result = await _questionService.GetAvailableAsync(pollId, userId!, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            return Ok(result.Value());
        }
        [HttpPost]
        public async Task<IActionResult> Vote(int pollId,VoteRequest request, CancellationToken cancellationToken)
        {
            var userId = User.GetUserId();
            var result = await _voteService.AddAsync(pollId, userId, request, cancellationToken);
            if (result.IsFailure)
                return result.ToProblem();
            return Created();
        }
    }
}
