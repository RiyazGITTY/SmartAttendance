using System.ComponentModel.DataAnnotations;

namespace SmartAttendance.Api.Models
{
    public class RegisterDto
    {
        [Required]
        [MinLength(3)]
        [MaxLength(20)]
        public string Username { get; set; }

        [Required]
        [MinLength(3)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$",
        ErrorMessage = "Password must contain letters and numbers")]
        public string Password { get; set; }

        [EmailAddress]
        public string Email { get; set; }
    }

}
