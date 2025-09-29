using SurveyManagementAPI.Models.Enums;

public class CreateQuestionDto
{
    public string Text { get; set; }
    public QuestionType Type { get; set; }
    public bool IsMandatory { get; set; }

    public List<string>? Options { get; set; } 
}