using Microsoft.EntityFrameworkCore;
using SurveyManagementAPI.Data;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Repositories.Interfaces;

namespace SurveyManagementAPI.Repositories
{
    public class AnswerRepository : IAnswerRepository
    {
        private readonly ApplicationDbContext _context;

        public AnswerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Answer> SaveAnswerAsync(Answer answer)
        {
            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();
            return answer;
        }
    }
}