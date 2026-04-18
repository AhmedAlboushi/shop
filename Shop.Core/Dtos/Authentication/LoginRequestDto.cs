using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Auth
{
    public class LoginRequestDto
    {
        [EmailAddress]
        [Required]
        public string Email { get; set; }

        [Required]

        public string Password { get; set; }    
    }
}
