using SurveyManagementAPI.Models.Enums;

namespace SurveyManagementAPI.DTOs.Question
{
    public class QuestionResponseDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public QuestionType Type { get; set; }

        public List<OptionDto> Options { get; set; }
    }

    public class OptionDto
    {
        public int DisplayOrder { get; set; }
        public string Text { get; set; }
    }
}