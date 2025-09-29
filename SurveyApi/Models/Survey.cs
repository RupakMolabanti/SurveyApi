namespace SurveyManagementAPI.Models
{
    public class Survey
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public string SellerId { get; set; }
        public User Seller { get; set; }

        public ICollection<Question> Questions { get; set; }
    }
}