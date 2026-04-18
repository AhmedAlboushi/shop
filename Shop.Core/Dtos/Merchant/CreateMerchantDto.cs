using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Merchant
{
    public class CreateMerchantDto

    {
        [Required]

        public int UserId { get; set; }

        [Required]
        [StringLength(50)]

        public string CompanyName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

    }
}
