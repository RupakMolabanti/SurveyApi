using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using SurveyManagementAPI.Controllers;
using SurveyManagementAPI.Services.Interfaces;
using SurveyManagementAPI.DTOs.Survey;

namespace SurveyManagementAPI.Tests
{
    public class SurveyControllerTests
    {
        private Mock<ISurveyService> _surveyServiceMock;
        private SurveyController _controller;

        [SetUp]
        public void Setup()
        {
            _surveyServiceMock = new Mock<ISurveyService>();
            _controller = new SurveyController(_surveyServiceMock.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "seller123"),
                new Claim(ClaimTypes.Role, "Seller")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task CreateSurvey_ValidRequest_ReturnsOk()
        {
            var dto = new CreateSurveyDto { Title = "New Survey" };
            var responseDto = new SurveyResponseDto
            {
                Id = 1,
                Title = "New Survey",
                SellerEmail = "seller@example.com"
            };

            _surveyServiceMock
                .Setup(s => s.CreateSurveyAsync("seller123", dto))
                .ReturnsAsync(responseDto);

            var result = await _controller.CreateSurvey(dto);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.StatusCode, Is.EqualTo(200));
            Assert.That(ok.Value, Is.EqualTo(responseDto));
        }

        [Test]
        public async Task GetSurvey_ExistingSurvey_ReturnsOk()
        {
            var responseDto = new SurveyResponseDto
            {
                Id = 1,
                Title = "Test Survey",
                SellerEmail = "seller@example.com"
            };

            _surveyServiceMock
                .Setup(s => s.GetSurveyByIdAsync(1))
                .ReturnsAsync(responseDto);

            var result = await _controller.GetSurvey(1);

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That(ok!.Value, Is.EqualTo(responseDto));
        }

        [Test]
        public async Task GetSurvey_NonExistingSurvey_ReturnsNotFound()
        {
            _surveyServiceMock
                .Setup(s => s.GetSurveyByIdAsync(99))
                .ReturnsAsync((SurveyResponseDto)null!);

            var result = await _controller.GetSurvey(99);

            Assert.That(result, Is.TypeOf<NotFoundResult>());
        }

        [Test]
        public async Task GetAllSurveys_ReturnsOkWithList()
        {
            var responseList = new List<SurveyResponseDto>
            {
                new SurveyResponseDto { Id = 1, Title = "Survey A", SellerEmail = "seller@example.com" },
                new SurveyResponseDto { Id = 2, Title = "Survey B", SellerEmail = "seller@example.com" }
            };

            _surveyServiceMock
                .Setup(s => s.GetAllSurveysAsync())
                .ReturnsAsync(responseList);

            var result = await _controller.GetAllSurveys();

            var ok = result as OkObjectResult;
            Assert.That(ok, Is.Not.Null);
            Assert.That((ok!.Value as List<SurveyResponseDto>)!.Count, Is.EqualTo(2));
        }
    }
}