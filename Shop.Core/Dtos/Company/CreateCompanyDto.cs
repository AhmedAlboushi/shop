
using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Company
{
    public class CreateCompanyDto
    {
        [Required]
        public int MerchantId { get; set; }
        [Required]
        [StringLength(50)]

        public string CompanyName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }


    }
}
