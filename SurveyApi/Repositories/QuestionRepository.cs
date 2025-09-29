using Microsoft.EntityFrameworkCore;
using SurveyManagementAPI.Data;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Repositories.Interfaces;

namespace SurveyManagementAPI.Repositories
{
    public class QuestionRepository : IQuestionRepository
    {
        private readonly ApplicationDbContext _context;

        public QuestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Question> AddQuestionAsync(Question question)
        {
            _context.Questions.Add(question);
            await _context.SaveChangesAsync();
            return question;
        }

        public async Task<IEnumerable<Question>> GetQuestionsBySurveyIdAsync(int surveyId)
        {
            return await _context.Questions
                .Include(q => q.Options)
                .Where(q => q.SurveyId == surveyId)
                .ToListAsync();
        }

        public async Task<Question?> GetQuestionByIdAsync(int questionId)
        {
            return await _context.Questions
                .Include(q => q.Options)
                .FirstOrDefaultAsync(q => q.Id == questionId);
        }
    }
}