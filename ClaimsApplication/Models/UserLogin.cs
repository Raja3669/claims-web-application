using System.ComponentModel.DataAnnotations;

namespace ClaimsApplication.Models
{
    public class UserLogin
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}
