using SurveyManagementAPI.DTOs.Question;
using SurveyManagementAPI.DTOs.Survey;

namespace SurveyManagementAPI.DTOs.Answer
{
    public class SurveyWithQuestionsDto
    {
        public SurveyResponseDto Survey { get; set; }
        public List<QuestionResponseDto> Questions { get; set; }
    }
}