using System.ComponentModel.DataAnnotations;

namespace SurveyBasket.Api.Authentication
{
    public class JwtOptions
    {
        public static string SectionName = "JWT";
        [Required]
        public  string Key { get; set; } = string.Empty;
        [Required]
        public  string Issuer { get; set; } = string.Empty;
        [Required]
        public string Audience { get; set; } = string.Empty;
        [Range(1, int.MaxValue, ErrorMessage = "ExpirationInMinutes must be greater than 0.")]
        public int ExpirationInMinutes { get; set; } 
    }
}
