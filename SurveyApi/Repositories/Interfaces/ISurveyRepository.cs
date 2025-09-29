using SurveyManagementAPI.Models;

namespace SurveyManagementAPI.Repositories.Interfaces
{
    public interface ISurveyRepository
    {
        Task<Survey> CreateSurveyAsync(Survey survey);
        Task<Survey?> GetSurveyByIdAsync(int id);
        Task<IEnumerable<Survey>> GetAllSurveysAsync(); // Added
    }
}