
using MediatR;

namespace Auth.Application.Features.Auth.Commands.LoginUser
{
    public class LoginCommand : IRequest<LoginResponse>
    {
        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
    }
}
