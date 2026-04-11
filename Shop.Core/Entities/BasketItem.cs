using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Core.Entities
{
    public class BasketItem
    {
        public int BasketItemId { get; set; }

        public int BasketId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        public decimal Total {  get; set; }


        public Basket Basket { get; set; }

        public Product Product { get; set; }
    }
}
