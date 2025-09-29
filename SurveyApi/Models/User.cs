using Microsoft.AspNetCore.Identity;

namespace SurveyManagementAPI.Models
{
    public class User : IdentityUser
    {
        public string Role { get; set; } 
    }
}