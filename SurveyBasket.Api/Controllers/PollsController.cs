using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            var polls = await _pollService.GetPollsAsync(cancellationToken);
            var pollResponses = polls.Adapt<IEnumerable<PollResponse>>();
            return Ok(pollResponses);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPoll( int id, CancellationToken cancellationToken)
        {
            var poll = await _pollService.GetPollAsync(id, cancellationToken);
            if (poll == null)
            {
                return NotFound();
            }
            var pollResponse = poll.Adapt<PollResponse>();
            return Ok(pollResponse);
        }
        [HttpPost]
        public async Task<IActionResult> AddPoll(CreatePollRequest request, CancellationToken cancellationToken)
        {
            var poll = request.Adapt<Poll>();
            var addedPoll = await _pollService.AddAsync(poll, cancellationToken);
            return CreatedAtAction(nameof(GetPoll), new { id = addedPoll.Id }, addedPoll.Adapt<PollResponse>());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePoll(int id, CreatePollRequest request, CancellationToken cancellationToken)
        {
            var poll = request.Adapt<Poll>();
            poll.Id = id;
            var isUpdated = await _pollService.UpdateAsync(poll, cancellationToken);
            if(!isUpdated)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePoll(int id, CancellationToken cancellationToken)
        {
            var isDeleted = await _pollService.DeleteAsync(id, cancellationToken);
            if(!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPut("{id}/toggle-publish")]
        public async Task<IActionResult> TogglePublishStatus(int id, CancellationToken cancellationToken)
        {
            var isToggled = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
            if (!isToggled)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
