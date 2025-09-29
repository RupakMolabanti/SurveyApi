using SurveyManagementAPI.Models;
using SurveyManagementAPI.Models.Enums;

namespace SurveyManagementAPI.Data
{
    public class DataSeeder
    {
        public static async Task SeedSampleSurvey(ApplicationDbContext context, string sellerId)
        {
            if (!context.Surveys.Any())
            {
                var survey = new Survey
                {
                    Title = "Product Feedback",
                    SellerId = sellerId,
                    Questions = new List<Question>
                    {
                        new Question
                        {
                            Text = "How satisfied are you?",
                            Type = QuestionType.SingleChoice,
                            Options = new List<Option>
                            {
                                new Option { Text = "Very satisfied" },
                                new Option { Text = "Neutral" },
                                new Option { Text = "Unsatisfied" }
                            }
                        },
                        new Question
                        {
                            Text = "What features do you use?",
                            Type = QuestionType.MultipleChoice,
                            Options = new List<Option>
                            {
                                new Option { Text = "Search" },
                                new Option { Text = "Wishlist" },
                                new Option { Text = "Reviews" }
                            }
                        },
                        new Question
                        {
                            Text = "Any suggestions?",
                            Type = QuestionType.Text
                        }
                    }
                };

                context.Surveys.Add(survey);
                await context.SaveChangesAsync();
            }
        }
    }
}