using System.ComponentModel.DataAnnotations;


namespace Shop.Core.Dtos.MerchantApplication
{
    public class CreateMerchantApplicationDto
    {
        [Required]

        public int CompanyTypeId { get; set; }

        [Required]
        [StringLength(50)]

        public string CompanyName { get; set; }

        [Required]
        [StringLength(500)]

        public string Description { get; set; }


    }
}
