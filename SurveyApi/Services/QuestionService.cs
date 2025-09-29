using SurveyManagementAPI.DTOs.Question;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Models.Enums;
using SurveyManagementAPI.Repositories.Interfaces;
using SurveyManagementAPI.Services.Interfaces;

namespace SurveyManagementAPI.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IQuestionRepository _questionRepo;
        private readonly ISurveyRepository _surveyRepo;

        public QuestionService(IQuestionRepository questionRepo, ISurveyRepository surveyRepo)
        {
            _questionRepo = questionRepo;
            _surveyRepo = surveyRepo;
        }

        public async Task<QuestionResponseDto> AddQuestionAsync(int surveyId, CreateQuestionDto dto)
        {
            var survey = await _surveyRepo.GetSurveyByIdAsync(surveyId);
            if (survey == null)
                throw new Exception("Survey not found");

            var question = new Question
            {
                Text = dto.Text,
                Type = dto.Type,
                SurveyId = surveyId,
                Options = dto.Type != QuestionType.Text
                    ? dto.Options.Select((text, index) => new Option
                    {
                        Text = text,
                        DisplayOrder = index + 1
                    }).ToList()
                    : new List<Option>()
            };

            var saved = await _questionRepo.AddQuestionAsync(question);

            return new QuestionResponseDto
            {
                Id = saved.Id,
                Text = saved.Text,
                Type = saved.Type,
                Options = saved.Options.Select(o => new OptionDto
                {
                    DisplayOrder = o.DisplayOrder,
                    Text = o.Text
                }).ToList()
            };
        }

        public async Task<IEnumerable<QuestionResponseDto>> GetQuestionsBySurveyAsync(int surveyId)
        {
            var questions = await _questionRepo.GetQuestionsBySurveyIdAsync(surveyId);

            return questions.Select(q => new QuestionResponseDto
            {
                Id = q.Id,
                Text = q.Text,
                Type = q.Type,
                Options = q.Options
                    .OrderBy(o => o.DisplayOrder)
                    .Select(o => new OptionDto
                    {
                        DisplayOrder = o.DisplayOrder,
                        Text = o.Text
                    }).ToList()
            });
        }
    }
}