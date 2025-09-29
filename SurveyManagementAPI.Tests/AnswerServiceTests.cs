using NUnit.Framework;
using Moq;
using SurveyManagementAPI.Services;
using SurveyManagementAPI.Repositories.Interfaces;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.DTOs.Answer;
using SurveyManagementAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace SurveyManagementAPI.Tests
{
    public class AnswerServiceTests
    {
        private Mock<IAnswerRepository> _answerRepoMock;
        private Mock<IQuestionRepository> _questionRepoMock;
        private AnswerService _service;

        [SetUp]
        public void Setup()
        {
            _answerRepoMock = new Mock<IAnswerRepository>();
            _questionRepoMock = new Mock<IQuestionRepository>();

            _answerRepoMock.Setup(a => a.SaveAnswerAsync(It.IsAny<Answer>()))
                .ReturnsAsync((Answer a) => a);

            _questionRepoMock.Setup(q => q.GetQuestionsBySurveyIdAsync(1))
                .ReturnsAsync(new List<Question>
                {
                    new Question
                    {
                        Id = 1,
                        Type = QuestionType.SingleChoice,
                        Options = new List<Option>
                        {
                            new Option { DisplayOrder = 1, Text = "Yes" },
                            new Option { DisplayOrder = 2, Text = "No" }
                        }
                    },
                    new Question
                    {
                        Id = 2,
                        Type = QuestionType.MultipleChoice,
                        Options = new List<Option>
                        {
                            new Option { DisplayOrder = 1, Text = "Red" },
                            new Option { DisplayOrder = 2, Text = "Blue" },
                            new Option { DisplayOrder = 3, Text = "Green" }
                        }
                    }
                });

            _service = new AnswerService(_answerRepoMock.Object, _questionRepoMock.Object);
        }

        [Test]
        public async Task SubmitSurveyAnswersAsync_ValidSingleChoice_ReturnsNormalizedText()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 1, Response = "1" }
                }
            };

            var result = await _service.SubmitSurveyAnswersAsync("buyer123", dto);

            Assert.That(result.Count(), Is.EqualTo(1));
            Assert.That(result.First().Response, Is.EqualTo("Yes"));
        }

        [Test]
        public async Task SubmitSurveyAnswersAsync_ValidMultipleChoice_ReturnsNormalizedText()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 2, Response = "1, 3" }
                }
            };

            var result = await _service.SubmitSurveyAnswersAsync("buyer123", dto);

            Assert.That(result.First().Response, Is.EqualTo("Red, Green"));
        }

        [Test]
        public void SubmitSurveyAnswersAsync_InvalidSingleChoice_ThrowsValidationException()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 1, Response = "5" }
                }
            };

            var ex = Assert.ThrowsAsync<ValidationException>(async () =>
                await _service.SubmitSurveyAnswersAsync("buyer123", dto));

            Assert.That(ex.Message, Does.Contain("Invalid option"));
        }

        [Test]
        public void SubmitSurveyAnswersAsync_InvalidMultipleChoice_ThrowsValidationException()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 2, Response = "1, 4" }
                }
            };

            var ex = Assert.ThrowsAsync<ValidationException>(async () =>
                await _service.SubmitSurveyAnswersAsync("buyer123", dto));

            Assert.That(ex.Message, Does.Contain("selected options are invalid"));
        }

        [Test]
        public void SubmitSurveyAnswersAsync_QuestionNotFound_ThrowsValidationException()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 99, Response = "1" }
                }
            };

            var ex = Assert.ThrowsAsync<ValidationException>(async () =>
                await _service.SubmitSurveyAnswersAsync("buyer123", dto));

            Assert.That(ex.Message, Does.Contain("does not exist"));
        }
    }
}