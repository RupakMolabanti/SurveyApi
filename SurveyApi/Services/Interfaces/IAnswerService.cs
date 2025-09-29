using SurveyManagementAPI.DTOs.Answer;

namespace SurveyManagementAPI.Services.Interfaces
{
    public interface IAnswerService
    {
        Task<IEnumerable<AnswerResponseDto>> SubmitSurveyAnswersAsync(string buyerId, SubmitSurveyAnswersDto dto); // ✅ Added
    }
}