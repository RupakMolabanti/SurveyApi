using SurveyManagementAPI.Models;

namespace SurveyManagementAPI.Repositories.Interfaces
{
    public interface IAnswerRepository
    {
        Task<Answer> SaveAnswerAsync(Answer answer);
    }
}