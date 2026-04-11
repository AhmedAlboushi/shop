
using System.ComponentModel.DataAnnotations;


namespace Shop.Core.Dtos.User
{
    public class UpdateUserDto
    {
        [Required]
        [StringLength(20)]
        public string UserName { get; set; }

    }
}
