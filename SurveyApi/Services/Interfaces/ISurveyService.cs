using SurveyManagementAPI.DTOs.Survey;

namespace SurveyManagementAPI.Services.Interfaces
{
    public interface ISurveyService
    {
        Task<SurveyResponseDto> CreateSurveyAsync(string sellerId, CreateSurveyDto dto);
        Task<SurveyResponseDto?> GetSurveyByIdAsync(int id);
        Task<IEnumerable<SurveyResponseDto>> GetAllSurveysAsync();
    }
}