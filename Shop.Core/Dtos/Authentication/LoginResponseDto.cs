
namespace Shop.Core.Dtos.Auth
{
    public class LoginResponseDto
    {
        public int UserId { get; set; }

        public string UserName { get; set; }
        public string RoleName { get; set; }

        public string Phone {  get; set; }
        public string Token { get; set; }

        public string RefreshToken { get; set; }
    }
}
