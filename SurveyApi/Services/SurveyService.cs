using SurveyManagementAPI.DTOs.Survey;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Repositories.Interfaces;
using SurveyManagementAPI.Services.Interfaces;

namespace SurveyManagementAPI.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly ISurveyRepository _surveyRepo;

        public SurveyService(ISurveyRepository surveyRepo)
        {
            _surveyRepo = surveyRepo;
        }

        public async Task<SurveyResponseDto> CreateSurveyAsync(string sellerId, CreateSurveyDto dto)
        {
            var survey = new Survey
            {
                Title = dto.Title,
                SellerId = sellerId
            };

            var created = await _surveyRepo.CreateSurveyAsync(survey);

            return new SurveyResponseDto
            {
                Id = created.Id,
                Title = created.Title,
                SellerEmail = created.Seller?.Email
            };
        }

        public async Task<SurveyResponseDto?> GetSurveyByIdAsync(int id)
        {
            var survey = await _surveyRepo.GetSurveyByIdAsync(id);
            if (survey == null) return null;

            return new SurveyResponseDto
            {
                Id = survey.Id,
                Title = survey.Title,
                SellerEmail = survey.Seller?.Email
            };
        }

        public async Task<IEnumerable<SurveyResponseDto>> GetAllSurveysAsync()
        {
            var surveys = await _surveyRepo.GetAllSurveysAsync();
            return surveys.Select(s => new SurveyResponseDto
            {
                Id = s.Id,
                Title = s.Title,
                SellerEmail = s.Seller?.Email
            });
        }
    }
}