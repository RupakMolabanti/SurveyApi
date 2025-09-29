using SurveyManagementAPI.Models;

namespace SurveyManagementAPI.Repositories.Interfaces
{
    public interface IQuestionRepository
    {
        Task<Question> AddQuestionAsync(Question question);
        Task<IEnumerable<Question>> GetQuestionsBySurveyIdAsync(int surveyId);
        Task<Question?> GetQuestionByIdAsync(int questionId);
    }
}