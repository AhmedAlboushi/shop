using System.ComponentModel.DataAnnotations;

namespace Shop.Core.Dtos.Merchant
{
    public class CreateMerchantDto

    {
        [Required]

        public int UserId { get; set; }


    }
}
