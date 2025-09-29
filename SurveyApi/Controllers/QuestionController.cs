using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveyManagementAPI.DTOs.Question;
using SurveyManagementAPI.Services.Interfaces;

namespace SurveyManagementAPI.Controllers
{
    [ApiController]
    [Route("api/surveys/{surveyId}/questions")]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionService _questionService;

        public QuestionController(IQuestionService questionService)
        {
            _questionService = questionService;
        }

        [Authorize(Roles = "Seller")]
        [HttpPost]
        public async Task<IActionResult> AddQuestion(int surveyId, CreateQuestionDto dto)
        {
            var result = await _questionService.AddQuestionAsync(surveyId, dto);
            return Ok(result);
        }

        [Authorize(Roles = "Buyer,Seller")]
        [HttpGet]
        public async Task<IActionResult> GetQuestions(int surveyId)
        {
            var result = await _questionService.GetQuestionsBySurveyAsync(surveyId);
            return Ok(result);
        }
    }
}