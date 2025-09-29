using Microsoft.EntityFrameworkCore;
using SurveyManagementAPI.Data;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Repositories.Interfaces;

namespace SurveyManagementAPI.Repositories
{
    public class SurveyRepository : ISurveyRepository
    {
        private readonly ApplicationDbContext _context;

        public SurveyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Survey> CreateSurveyAsync(Survey survey)
        {
            _context.Surveys.Add(survey);
            await _context.SaveChangesAsync();
            return await _context.Surveys.Include(s => s.Seller).FirstAsync(s => s.Id == survey.Id);
        }

        public async Task<Survey?> GetSurveyByIdAsync(int id)
        {
            return await _context.Surveys
                .Include(s => s.Seller)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Survey>> GetAllSurveysAsync()
        {
            return await _context.Surveys
                .Include(s => s.Seller)
                .ToListAsync();
        }
    }
}