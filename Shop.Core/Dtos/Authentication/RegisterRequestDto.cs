
using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [StringLength(20)]
        public string UserName { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [Phone]
        public string Phone {  get; set; } = null!;

        [Required]
        [StringLength(25, MinimumLength = 8)]
        public string Password { get; set; } = null!;
    }
}
