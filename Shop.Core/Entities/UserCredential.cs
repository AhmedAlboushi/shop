
namespace Shop.Core.Entities
{
    public class UserCredential
    {
        public int UserCredentialId { get; set; }

      public string?  RefreshTokenHash {  get; set; }

        public DateTime? RefreshTokenExpirationDate { get; set; }
        public DateTime? RefreshTokenRevokedAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }
    }
}
