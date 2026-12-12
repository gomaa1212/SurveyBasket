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
    public class PollsController(IPollService _pollService) : ControllerBase
    {
       
        [HttpGet]
        public async Task<IActionResult> GetPolls(CancellationToken cancellationToken)
        {
            var pollResponses = await _pollService.GetPollsAsync(cancellationToken);
            return Ok(pollResponses);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPoll( int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.GetPollAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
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
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: result.Error.Code, detail: result.Error.Description);
            }
            return CreatedAtAction(nameof(GetPoll), new { id = result.Value().Id }, result.Value());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePoll(int id, CreatePollRequest request, CancellationToken cancellationToken)
        {
            if(id != request.Id)
            {
                return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Bad Request", detail: "Poll ID mismatch");
            }
            var result = await _pollService.UpdateAsync(request, cancellationToken);
            if (result.IsFailure)
            {
                return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            }
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePoll(int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.DeleteAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            }
            return NoContent();
        }
        [HttpPut("{id}/toggle-publish")]
        public async Task<IActionResult> TogglePublishStatus(int id, CancellationToken cancellationToken)
        {
            var result = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
            if (result.IsFailure)
            {
                return Problem(statusCode: StatusCodes.Status404NotFound, title: result.Error.Code, detail: result.Error.Description);
            }
            return NoContent();
        }
    }
}
