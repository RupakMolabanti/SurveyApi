using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SurveyManagementAPI.DTOs.Answer;
using SurveyManagementAPI.Services.Exceptions;
using SurveyManagementAPI.Services.Interfaces;
using System.Security.Claims;

namespace SurveyManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Buyer")]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerService _answerService;
        private readonly ILogger<AnswerController> _logger;

        public AnswerController(IAnswerService answerService, ILogger<AnswerController> logger)
        {
            _answerService = answerService;
            _logger = logger;
        }

        [HttpPost("submit-survey")]
        public async Task<IActionResult> SubmitSurveyAnswers(SubmitSurveyAnswersDto dto)
        {
            var buyerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _logger.LogInformation("Buyer {BuyerId} is submitting survey {SurveyId}", buyerId, dto.SurveyId);

            try
            {
                var result = await _answerService.SubmitSurveyAnswersAsync(buyerId, dto);
                _logger.LogInformation("Survey {SurveyId} answers submitted successfully by buyer {BuyerId}", dto.SurveyId, buyerId);
                return Ok(result);
            }
            catch (InvalidAnswerException ex)
            {
                _logger.LogWarning("Invalid answer submission by buyer {BuyerId} for survey {SurveyId}: {Message}", buyerId, dto.SurveyId, ex.Message);
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while submitting survey {SurveyId} by buyer {BuyerId}", dto.SurveyId, buyerId);
                return StatusCode(500, new { error = "An unexpected error occurred." });
            }
        }

        [HttpGet("survey/{surveyId}/questions")]
        public async Task<IActionResult> GetSurveyAndQuestions(
            int surveyId,
            [FromServices] ISurveyService surveyService,
            [FromServices] IQuestionService questionService)
        {
            _logger.LogInformation("Buyer requested survey {SurveyId} with questions", surveyId);

            var survey = await surveyService.GetSurveyByIdAsync(surveyId);
            if (survey == null)
            {
                _logger.LogWarning("Survey {SurveyId} not found", surveyId);
                return NotFound();
            }

            var questions = await questionService.GetQuestionsBySurveyAsync(surveyId);

            var dto = new SurveyWithQuestionsDto
            {
                Survey = survey,
                Questions = questions.ToList()
            };

            _logger.LogInformation("Survey {SurveyId} with {Count} questions returned to buyer", surveyId, dto.Questions.Count);
            return Ok(dto);
        }
    }
}