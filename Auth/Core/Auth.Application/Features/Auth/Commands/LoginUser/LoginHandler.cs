
using Auth.Application.Common.Helpers;
using Auth.Application.Contracts.Authentication;
using Auth.Application.Contracts.Persistence;
using MediatR;

namespace Auth.Application.Features.Auth.Commands.LoginUser
{
    public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IJwtTokenService _jwtService;
        private readonly IAuthReaderRepository _authReader;
        private readonly IAuthWriterRepository _authWriter;

        public LoginHandler(IJwtTokenService jwtService,
        IAuthReaderRepository authReader,
        IAuthWriterRepository authWriter)
        {
            _authReader = authReader;
            _authWriter = authWriter;
            _jwtService = jwtService;   
        }
        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _authReader.GetAsync(x => x.UserName == request.UserNameOrEmail 
            || x.Email == request.UserNameOrEmail);

            if (user == null)
                throw new Exception("Invalid credentials");

            // 2. Validate password
            var isPasswordValid = PasswordHelper.VerifyPassword(request.Password, user.PasswordHash, user.PasswordSalt);

            if (!isPasswordValid)
                throw new Exception("Invalid credentials");           

            // Validate password here...

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // 4. Attach refresh token to user
            refreshToken.UserId = user.UserId;

            await _authWriter.AddRefreshTokenAsync(refreshToken);

            return new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token,
                //RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15) // Example expiration
            };

        }
    }
}
