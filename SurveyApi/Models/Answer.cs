using SurveyManagementAPI.Models;

public class Answer
{
    public int Id { get; set; }

    public string BuyerId { get; set; }
    public User Buyer { get; set; }

    public int QuestionId { get; set; }
    public Question Question { get; set; }

    public int SurveyId { get; set; } 
    public Survey Survey { get; set; } 

    public string Response { get; set; }
}