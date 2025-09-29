using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SurveyManagementAPI.Models;
using SurveyManagementAPI.Models.Enums;

namespace SurveyManagementAPI.Data
{
    public class DbInitializer
    {
        public static async Task SeedRolesAndUsersAsync(RoleManager<IdentityRole> roleManager, UserManager<User> userManager)
        {
            string[] roles = { "Seller", "Buyer" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var seller = new User { UserName = "seller@test.com", Email = "seller@test.com", Role = "Seller" };
            var buyer = new User { UserName = "buyer@test.com", Email = "buyer@test.com", Role = "Buyer" };

            if (await userManager.FindByEmailAsync(seller.Email) == null)
            {
                await userManager.CreateAsync(seller, "Seller@123");
                await userManager.AddToRoleAsync(seller, "Seller");
            }

            if (await userManager.FindByEmailAsync(buyer.Email) == null)
            {
                await userManager.CreateAsync(buyer, "Buyer@123");
                await userManager.AddToRoleAsync(buyer, "Buyer");
            }

            // Load configuration for connection string
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(config.GetConnectionString("DefaultConnection"))
                .Options;

            using var context = new ApplicationDbContext(options);

            var sellerUser = await userManager.FindByEmailAsync("seller@test.com");
            if (sellerUser != null && !context.Surveys.Any())
            {
                var survey = new Survey
                {
                    Title = "Customer Satisfaction Survey",
                    SellerId = sellerUser.Id
                };

                context.Surveys.Add(survey);

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error saving survey: " + ex.Message);
                    throw;
                }

                var questions = new List<Question>
                {
                    new Question
                    {
                        Text = "How satisfied are you with our service?",
                        Type = QuestionType.SingleChoice,
                        SurveyId = survey.Id,
                        Options = new List<Option>
                        {
                            new Option { Text = "Very satisfied" },
                            new Option { Text = "Satisfied" },
                            new Option { Text = "Neutral" },
                            new Option { Text = "Dissatisfied" }
                        }
                    },
                    new Question
                    {
                        Text = "What can we improve?",
                        Type = QuestionType.Text,
                        SurveyId = survey.Id
                    },
                    new Question
                    {
                        Text = "Which features do you use most often?",
                        Type = QuestionType.MultipleChoice,
                        SurveyId = survey.Id,
                        Options = new List<Option>
                        {
                            new Option { Text = "Search" },
                            new Option { Text = "Recommendations" },
                            new Option { Text = "Notifications" },
                            new Option { Text = "Analytics Dashboard" }
                        }
                    }
                };

                context.Questions.AddRange(questions);

                try
                {
                    await context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error saving questions: " + ex.Message);
                    throw;
                }
            }
        }
    }
}