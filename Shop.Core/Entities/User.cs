
namespace Shop.Core.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string UserName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
        public string PasswordHash { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int RoleId { get; set; }

        public bool IsActive { get; set; }

        public Role Role { get; set; }

        public UserCredential UserCredential { get; set; }

        public Basket Basket { get; set; }

        public ICollection<UserAddress> UserAddresses { get; set; }
    }
}
