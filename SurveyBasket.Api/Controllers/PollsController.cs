using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Api.Models;
using SurveyBasket.Api.Services;
using System.Runtime.CompilerServices;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PollsController(IPollService _pollService) : ControllerBase
    {
        
        [HttpGet]
        public IActionResult GetPolls()
        {
            return Ok(_pollService.GetPolls());
        }
        [HttpGet("{id}")]
        public IActionResult GetPoll(int id)
        {
            var poll = _pollService.GetPoll(id);
            if (poll == null)
            {
                return NotFound();
            }
            return Ok(poll);
        }
        [HttpPost]
        public IActionResult AddPoll(Poll poll)
        {
            var addedPoll = _pollService.Add(poll);
            return CreatedAtAction(nameof(GetPoll), new { id = addedPoll.Id },addedPoll);
        }
        [HttpPut("{id}")]
        public IActionResult UpdatePoll(int id, Poll poll)
        {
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
