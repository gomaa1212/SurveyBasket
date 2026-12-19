using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Polls;
using SurveyBasket.Api.Entities;
using SurveyBasket.Api.Services;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PollsController(IPollService _pollService) : ControllerBase
    {
       
        [HttpGet]
        public async Task<IActionResult> GetPolls(CancellationToken cancellationToken)
        {
            var pollResponses = await _pollService.GetPollsAsync(cancellationToken);
            return Ok(pollResponses);
        }
        [HttpGet("current")]
        public async Task<IActionResult> GetCurrentPolls(CancellationToken cancellationToken)
        {
            var pollResponses = await _pollService.GetCurrentPollsAsync(cancellationToken);
            return Ok(pollResponses);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPoll( int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.GetPollAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            var pollResponse = result.Value();
            return Ok(pollResponse);
        }
        [HttpPost]
        public async Task<IActionResult> AddPoll(CreatePollRequest request, CancellationToken cancellationToken)
        {
            var result = await _pollService.AddAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            return CreatedAtAction(nameof(GetPoll), new { id = result.Value().Id }, result.Value());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePoll(int id, CreatePollRequest request, CancellationToken cancellationToken)
        {
            var result = await _pollService.UpdateAsync(id,request, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePoll(int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.DeleteAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            return NoContent();
        }
        [HttpPut("{id}/toggle-publish")]
        public async Task<IActionResult> TogglePublishStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return result.ToProblem();
            }
            return NoContent();
        }
    }
}
