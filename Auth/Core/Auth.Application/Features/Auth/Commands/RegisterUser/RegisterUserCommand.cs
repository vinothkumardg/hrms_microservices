
using Auth.Domain.Enums;
using MediatR;

namespace Auth.Application.Features.Auth.Commands.RegisterUser
{
    public class RegisterUserCommand : IRequest<RegisterUserResponse>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }
        public string EmployeeId { get; set; }
        public string PhoneNumber { get; set; }
    }
}
