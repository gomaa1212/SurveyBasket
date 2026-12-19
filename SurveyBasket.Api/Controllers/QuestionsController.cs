using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Api.Abstractions;
using SurveyBasket.Api.Contracts.Questions;
using SurveyBasket.Api.Services;

namespace SurveyBasket.Api.Controllers
{
    [Route("api/Polls/{pollId}/[controller]")]
    [ApiController]
    [Authorize]
    public class QuestionsController : ControllerBase
    {
        private readonly IQuestionService _questionService;
        public QuestionsController(IQuestionService questionService)
        {
            _questionService = questionService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll(int pollId,CancellationToken cancellation)
        {
            var result = await _questionService.GetAllAsync(pollId, cancellation);
            if(result.IsFailure)
            {
                return result.ToProblem();
            }
            return Ok(result.Value());
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int pollId,int id,CancellationToken cancellationToken)
        {
            var result = await _questionService.GetAsync(pollId, id, cancellationToken);
            if(result.IsFailure)
            {
                return result.ToProblem();
            }
            return Ok(result.Value());
        }
        [HttpPost]
        public async Task<IActionResult> Add(int pollId,QuestionRequest request,CancellationToken cancellationToken)
        {
            var result = await _questionService.AddAsync(pollId, request, cancellationToken);

            if (result.IsFailure)
                return result.ToProblem();

            return CreatedAtAction(nameof(Get), new { pollId = pollId, id = result.Value().Id }, result.Value());
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int pollId,int id, QuestionRequest request, CancellationToken cancelationToken)
        {
            var result = await _questionService.UpdateAsync(pollId, id, request, cancelationToken);
            if(result.IsFailure)
            {
                return result.ToProblem();
            }
            return NoContent();
        }
        [HttpPost("{id}/toggle-status")]
        public async Task<IActionResult> ToggleStatus(int pollId,int id,CancellationToken cancellationToken)
        {
            var result = await _questionService.ToggleStatusAsync(pollId, id, cancellationToken);
            if(result.IsFailure)
            {
                return result.ToProblem();
            }
            return NoContent();
        }
    }
}
