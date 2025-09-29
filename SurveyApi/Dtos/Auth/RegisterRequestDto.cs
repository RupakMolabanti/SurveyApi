namespace SurveyManagementAPI.DTOs.Auth
{
    public class RegisterRequestDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Seller" or "Buyer"
    }
}