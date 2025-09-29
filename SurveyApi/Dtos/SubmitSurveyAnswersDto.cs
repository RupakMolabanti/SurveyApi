namespace SurveyManagementAPI.DTOs.Answer
{
    public class SubmitSurveyAnswersDto
    {
        public int SurveyId { get; set; } // Required to link all answers to a survey

        public List<AnswerDto> Answers { get; set; } = new();
    }

    public class AnswerDto
    {
        public int QuestionId { get; set; } // Each answer targets a specific question
        public string Response { get; set; } // Can be text or comma-separated for multiple choice
    }
}