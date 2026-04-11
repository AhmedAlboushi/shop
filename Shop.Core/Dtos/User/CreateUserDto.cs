using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.User
{
    public class CreateUserDto
    {
        [Required]
        [StringLength(20)]
        public string UserName { get; set; }


        [Required]
        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; }


        [Required]
        [StringLength(50)]
        public string Password { get; set; }    



    }
}
