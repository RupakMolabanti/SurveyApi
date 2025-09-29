namespace SurveyManagementAPI.DTOs.Answer
{
    public class AnswerResponseDto
    {
        public int QuestionId { get; set; }       // Identifies the question answered
        public int SurveyId { get; set; }         // Identifies the survey the answer belongs to
        public string Response { get; set; }      // The actual answer text or choices
    }
}