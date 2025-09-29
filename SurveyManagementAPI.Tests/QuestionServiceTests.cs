using NUnit.Framework;
using Moq;
using SurveyManagementAPI.Services;
using SurveyManagementAPI.Repositories.Interfaces;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.DTOs.Question;
using SurveyManagementAPI.Models.Enums;

namespace SurveyManagementAPI.Tests
{
    public class QuestionServiceTests
    {
        private Mock<IQuestionRepository> _questionRepoMock;
        private Mock<ISurveyRepository> _surveyRepoMock;
        private QuestionService _service;

        [SetUp]
        public void Setup()
        {
            _questionRepoMock = new Mock<IQuestionRepository>();
            _surveyRepoMock = new Mock<ISurveyRepository>();

            _surveyRepoMock.Setup(r => r.GetSurveyByIdAsync(1))
                .ReturnsAsync(new Survey { Id = 1, Title = "Test Survey" });

            _questionRepoMock.Setup(r => r.AddQuestionAsync(It.IsAny<Question>()))
                .ReturnsAsync((Question q) => q);

            _service = new QuestionService(_questionRepoMock.Object, _surveyRepoMock.Object);
        }

        [Test]
        public async Task AddQuestionAsync_AssignsDisplayOrderCorrectly()
        {
            var dto = new CreateQuestionDto
            {
                Text = "Choose one",
                Type = QuestionType.SingleChoice,
                Options = new List<string> { "A", "B", "C" }
            };

            var result = await _service.AddQuestionAsync(1, dto);

            Assert.That(result.Options.Count, Is.EqualTo(3));
            Assert.That(result.Options[0].DisplayOrder, Is.EqualTo(1));
            Assert.That(result.Options[0].Text, Is.EqualTo("A"));
            Assert.That(result.Options[1].DisplayOrder, Is.EqualTo(2));
            Assert.That(result.Options[1].Text, Is.EqualTo("B"));
            Assert.That(result.Options[2].DisplayOrder, Is.EqualTo(3));
            Assert.That(result.Options[2].Text, Is.EqualTo("C"));
        }

        [Test]
        public void AddQuestionAsync_ThrowsIfSurveyNotFound()
        {
            _surveyRepoMock.Setup(r => r.GetSurveyByIdAsync(99))
                .ReturnsAsync((Survey)null);

            var dto = new CreateQuestionDto
            {
                Text = "Invalid survey",
                Type = QuestionType.SingleChoice,
                Options = new List<string> { "X", "Y" }
            };

            var ex = Assert.ThrowsAsync<InvalidOperationException>(async () =>
                await _service.AddQuestionAsync(99, dto));

            Assert.That(ex.Message, Does.Contain("Survey not found"));
        }

        [Test]
        public void AddQuestionAsync_ThrowsIfOptionsAreEmpty()
        {
            var dto = new CreateQuestionDto
            {
                Text = "Empty options",
                Type = QuestionType.SingleChoice,
                Options = new List<string>() // Empty
            };

            var ex = Assert.ThrowsAsync<ArgumentException>(async () =>
                await _service.AddQuestionAsync(1, dto));

            Assert.That(ex.Message, Does.Contain("Options cannot be empty"));
        }
    }
}