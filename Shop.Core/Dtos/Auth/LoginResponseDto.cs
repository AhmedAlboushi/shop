using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Core.Dtos.Auth
{
    public class LoginResponseDto
    {
        public required int UserId { get; set; }

        public required string UserName { get; set; }
        public required string RoleName { get; set; }

        public required string Token { get; set; }

        public required string RefreshToken { get; set; }
    }
}
