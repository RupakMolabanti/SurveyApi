using SurveyManagementAPI.DTOs.Question;

namespace SurveyManagementAPI.Services.Interfaces
{
    public interface IQuestionService
    {
        Task<QuestionResponseDto> AddQuestionAsync(int surveyId, CreateQuestionDto dto);
        Task<IEnumerable<QuestionResponseDto>> GetQuestionsBySurveyAsync(int surveyId);
    }
}