
namespace Auth.Application.Features.Auth.Commands.LoginUser
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; } // raw token returned to client
        //public DateTime RefreshTokenExpiresAt { get; set; }
        public DateTime AccessTokenExpiresAt { get; set; }
    }
}
