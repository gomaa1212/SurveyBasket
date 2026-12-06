using Mapster;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Api.Contracts.Requests;
using SurveyBasket.Api.Contracts.Responses;
using SurveyBasket.Api.Models;
using SurveyBasket.Api.Services;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController(IPollService _pollService) : ControllerBase
    {
        
        [HttpGet]
        public IActionResult GetPolls()
        {
            var polls = _pollService.GetPolls();
            var pollResponses = polls.Adapt<IEnumerable<PollResponse>>();
            return Ok(pollResponses);
        }
        [HttpGet("{id}")]
        public IActionResult GetPoll(int id)
        {
            var poll = _pollService.GetPoll(id);
            if (poll == null)
            {
                return NotFound();
            }
            var pollResponse = poll.Adapt<PollResponse>();
            return Ok(pollResponse);
        }
        [HttpPost]
        public IActionResult AddPoll(CreatePollRequest request)
        {
            var poll = request.Adapt<Poll>();
            var addedPoll = _pollService.Add(poll);
            return CreatedAtAction(nameof(GetPoll), new { id = addedPoll.Id },addedPoll.Adapt<PollResponse>());
        }
        [HttpPut("{id}")]
        public IActionResult UpdatePoll(int id, CreatePollRequest request)
        {
            var poll = request.Adapt<Poll>();
            poll.Id = id;
            var isUpdated = _pollService.Update(poll);
            if(!isUpdated)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeletePoll(int id)
        {
            var isDeleted = _pollService.Delete(id);
            if(!isDeleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
