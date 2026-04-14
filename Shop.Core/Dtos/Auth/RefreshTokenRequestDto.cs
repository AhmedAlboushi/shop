
using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Auth
{
    public class RefreshTokenRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string RefreshToken { get; set; }
    }
}
