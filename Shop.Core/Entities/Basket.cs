
namespace Shop.Core.Entities
{
    public class Basket
    {
        public int BasketId { get; set; }

        public int UserId { get; set; }


       public User User { get; set; }

        public ICollection<BasketItem> BasketItems { get; set; }
    }
}
