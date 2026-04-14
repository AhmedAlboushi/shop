
namespace Shop.Core.Entities
{
    public class UserAddress
    {
        public int UserAddressId { get; set; }
        public int UserId { get; set; }

        public string City { get; set; }
        public string District { get; set; }
        public string Street { get; set; }
        public string BuildingNo { get; set; }
        public string ApartmentNo { get; set; }
        public string? Notes { get; set; }


        public User User { get; set; }
    }
}
