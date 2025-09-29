using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SurveyManagementAPI.DTOs.Survey;
using SurveyManagementAPI.Services.Interfaces;
using System.Security.Claims;

namespace SurveyManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SurveyController : ControllerBase
    {
        private readonly ISurveyService _surveyService;

        public SurveyController(ISurveyService surveyService)
        {
            _surveyService = surveyService;
        }

        [Authorize(Roles = "Seller")]
        [HttpPost]
        public async Task<IActionResult> CreateSurvey(CreateSurveyDto dto)
        {
            var sellerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _surveyService.CreateSurveyAsync(sellerId, dto);
            return Ok(result);
        }

        [Authorize(Roles = "Buyer,Seller")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSurvey(int id)
        {
            var result = await _surveyService.GetSurveyByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [Authorize(Roles = "Buyer,Seller")]
        [HttpGet]
        public async Task<IActionResult> GetAllSurveys()
        {
            var result = await _surveyService.GetAllSurveysAsync();
            return Ok(result);
        }

    }
}