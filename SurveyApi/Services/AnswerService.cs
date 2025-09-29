using SurveyManagementAPI.DTOs.Answer;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Models.Enums;
using SurveyManagementAPI.Repositories.Interfaces;
using SurveyManagementAPI.Services.Exceptions;
using SurveyManagementAPI.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace SurveyManagementAPI.Services
{
    public class AnswerService : IAnswerService
    {
        private readonly IAnswerRepository _answerRepo;
        private readonly IQuestionRepository _questionRepo;

        public AnswerService(IAnswerRepository answerRepo, IQuestionRepository questionRepo)
        {
            _answerRepo = answerRepo;
            _questionRepo = questionRepo;
        }

        public async Task<IEnumerable<AnswerResponseDto>> SubmitSurveyAnswersAsync(string buyerId, SubmitSurveyAnswersDto dto)
        {
            var responses = new List<AnswerResponseDto>();
            var allQuestions = await _questionRepo.GetQuestionsBySurveyIdAsync(dto.SurveyId);

            foreach (var answerDto in dto.Answers)
            {
                var question = allQuestions.FirstOrDefault(q => q.Id == answerDto.QuestionId);
                if (question == null)
                    throw new ValidationException($"Question {answerDto.QuestionId} does not exist.");

                var submittedRaw = answerDto.Response.Trim();

                if (question.Type == QuestionType.SingleChoice)
                {
                    var validOptions = question.Options.ToDictionary(o => o.DisplayOrder, o => o.Text);

                    if (!int.TryParse(submittedRaw, out int selected) || !validOptions.ContainsKey(selected))
                        throw new ValidationException($"Invalid option '{submittedRaw}' for question {question.Id}");

                    submittedRaw = validOptions[selected];
                }

                else if (question.Type == QuestionType.MultipleChoice)
                {
                    var validOptions = question.Options.ToDictionary(o => o.DisplayOrder, o => o.Text);

                    var selectedIndices = submittedRaw.Split(',')
                        .Select(r => r.Trim())
                        .Where(r => int.TryParse(r, out _))
                        .Select(int.Parse);

                    if (!selectedIndices.All(i => validOptions.ContainsKey(i)))
                        throw new ValidationException($"One or more selected options are invalid for question {question.Id}");

                    var normalized = selectedIndices.Select(i => validOptions[i]);
                    submittedRaw = string.Join(", ", normalized);
                }

                var answer = new Answer
                {
                    BuyerId = buyerId,
                    QuestionId = answerDto.QuestionId,
                    SurveyId = dto.SurveyId,
                    Response = submittedRaw
                };

                var saved = await _answerRepo.SaveAnswerAsync(answer);

                responses.Add(new AnswerResponseDto
                {
                    QuestionId = saved.QuestionId,
                    SurveyId = saved.SurveyId,
                    Response = saved.Response
                });
            }

            return responses;
        }
    }
}