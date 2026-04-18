
namespace Shop.Core.Dtos.Auth
{
    public class RegisterResponseDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }

        public string Email { get; set; }

        public string Phone {  get; set; }
        public DateTime CreatedAt { get; set; }

        public string RoleName { get; set; }

        public bool IsActive { get; set; }
    }
}
