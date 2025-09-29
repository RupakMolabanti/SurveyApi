using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using SurveyManagementAPI.Controllers;
using SurveyManagementAPI.Services.Interfaces;
using SurveyManagementAPI.Services.Exceptions;
using SurveyManagementAPI.DTOs.Answer;
using SurveyManagementAPI.DTOs.Question;
using SurveyManagementAPI.DTOs.Survey;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Models.Enums;

namespace SurveyManagementAPI.Tests
{
    public class AnswerControllerTests
    {
        private Mock<IAnswerService> _answerServiceMock;
        private Mock<ISurveyService> _surveyServiceMock;
        private Mock<IQuestionService> _questionServiceMock;
        private Mock<ILogger<AnswerController>> _loggerMock;
        private AnswerController _controller;

        [SetUp]
        public void Setup()
        {
            _answerServiceMock = new Mock<IAnswerService>();
            _surveyServiceMock = new Mock<ISurveyService>();
            _questionServiceMock = new Mock<IQuestionService>();
            _loggerMock = new Mock<ILogger<AnswerController>>();

            _controller = new AnswerController(_answerServiceMock.Object, _loggerMock.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "buyer123"),
                new Claim(ClaimTypes.Role, "Buyer")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task SubmitSurveyAnswers_ValidRequest_ReturnsOk()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 1, Response = "1" }
                }
            };

            var mockResponses = new List<AnswerResponseDto>
            {
                new AnswerResponseDto { QuestionId = 1, SurveyId = 1, Response = "Yes" }
            };

            _answerServiceMock
                .Setup(s => s.SubmitSurveyAnswersAsync("buyer123", dto))
                .Returns(Task.FromResult(mockResponses.AsEnumerable()));

            var result = await _controller.SubmitSurveyAnswers(dto);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.StatusCode, Is.EqualTo(200));
            Assert.That(ok.Value, Is.EqualTo(mockResponses));
        }

        [Test]
        public async Task SubmitSurveyAnswers_InvalidAnswerException_ReturnsBadRequest()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 1, Response = "invalid" }
                }
            };

            _answerServiceMock
                .Setup(s => s.SubmitSurveyAnswersAsync("buyer123", dto))
                .ThrowsAsync(new InvalidAnswerException("Invalid response"));

            var result = await _controller.SubmitSurveyAnswers(dto);

            var badRequest = result as BadRequestObjectResult;
            Assert.That(badRequest, Is.Not.Null);
            Assert.That(badRequest!.StatusCode, Is.EqualTo(400));
            Assert.That(badRequest.Value, Is.TypeOf<Dictionary<string, string>>());
        }

        [Test]
        public async Task SubmitSurveyAnswers_UnexpectedException_ReturnsServerError()
        {
            var dto = new SubmitSurveyAnswersDto
            {
                SurveyId = 1,
                Answers = new List<AnswerDto>
                {
                    new AnswerDto { QuestionId = 1, Response = "1" }
                }
            };

            _answerServiceMock
                .Setup(s => s.SubmitSurveyAnswersAsync("buyer123", dto))
                .ThrowsAsync(new Exception("Unexpected"));

            var result = await _controller.SubmitSurveyAnswers(dto);

            var error = result as ObjectResult;
            Assert.That(error, Is.Not.Null);
            Assert.That(error!.StatusCode, Is.EqualTo(500));
            Assert.That(error.Value, Is.TypeOf<Dictionary<string, string>>());
        }

        [Test]
        public async Task GetSurveyAndQuestions_ValidSurvey_ReturnsOk()
        {
            var survey = new SurveyResponseDto
            {
                Id = 1,
                Title = "Test Survey",
                SellerEmail = "seller@example.com"
            };

            var questions = new List<QuestionResponseDto>
            {
                new QuestionResponseDto
                {
                    Id = 1,
                    Text = "Q1",
                    Type = QuestionType.SingleChoice,
                    Options = new List<OptionDto>
                    {
                        new OptionDto { DisplayOrder = 1, Text = "Yes" },
                        new OptionDto { DisplayOrder = 2, Text = "No" }
                    }
                },
                new QuestionResponseDto
                {
                    Id = 2,
                    Text = "Q2",
                    Type = QuestionType.MultipleChoice,
                    Options = new List<OptionDto>
                    {
                        new OptionDto { DisplayOrder = 1, Text = "Red" },
                        new OptionDto { DisplayOrder = 2, Text = "Blue" }
                    }
                }
            };

            _surveyServiceMock
                .Setup(s => s.GetSurveyByIdAsync(1))
                .Returns(Task.FromResult(survey));

            _questionServiceMock
                .Setup(q => q.GetQuestionsBySurveyAsync(1))
                .Returns(Task.FromResult(questions.AsEnumerable()));

            var result = await _controller.GetSurveyAndQuestions(1, _surveyServiceMock.Object, _questionServiceMock.Object);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);

            var dto = ok!.Value as SurveyWithQuestionsDto;
            Assert.That(dto, Is.Not.Null);
            Assert.That(dto!.Survey.Id, Is.EqualTo(1));
            Assert.That(dto.Questions.Count, Is.EqualTo(2));
            Assert.That(dto.Questions[0].Text, Is.EqualTo("Q1"));
        }

        [Test]
        public async Task GetSurveyAndQuestions_SurveyNotFound_ReturnsNotFound()
        {
            _surveyServiceMock
                .Setup(s => s.GetSurveyByIdAsync(99))
                .Returns(Task.FromResult((SurveyResponseDto)null!));

            var result = await _controller.GetSurveyAndQuestions(99, _surveyServiceMock.Object, _questionServiceMock.Object);

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }
    }
}