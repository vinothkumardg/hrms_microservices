using Auth.Application.Common.Helpers;
using Auth.Application.Contracts.Persistence;
using Auth.Domain.Entities;
using AutoMapper;
using MediatR;

namespace Auth.Application.Features.Auth.Commands.RegisterUser
{
    public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, RegisterUserResponse>
    {
        private readonly IAuthWriterRepository _authWriterRepository;
        private readonly IAuthReaderRepository _authReaderRepository;
        private readonly IMapper _mapper;
        public RegisterUserHandler(IAuthWriterRepository authWriterRepository, 
            IAuthReaderRepository authReaderRepository,
            IMapper mapper)
        {
            _authWriterRepository = authWriterRepository;
            _authReaderRepository = authReaderRepository;
            _mapper = mapper;
        }

        public async Task<RegisterUserResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // 1️⃣ Check if email exists
            if (await _authReaderRepository.ExistsByEmail(request.Email))
                throw new Exception("User already exists with this email");

            // 2️⃣ Generate password hash & salt
            PasswordHelper.CreatePasswordHash(
                request.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt
            );

            var user = _mapper.Map<User>(request);

            // 4️⃣ Set values not from AutoMapper
            user.UserId = Guid.NewGuid();
            user.PasswordHash = passwordHash;
            user.PasswordSalt = passwordSalt;

            await _authWriterRepository.AddAsync(user);

            // 5️⃣ Create Refresh Token
            var refreshToken = new RefreshToken
            {
                RefreshTokenId = Guid.NewGuid(),
                Token = Guid.NewGuid().ToString(),  // Later you replace with secure generator
                UserId = user.UserId,
                ExpiresAt = DateTime.UtcNow.AddDays(30),
                CreatedAt = DateTime.UtcNow,
                RevokedAt = null,
            };

            await _authWriterRepository.AddRefreshTokenAsync(refreshToken);

            return new RegisterUserResponse
            {
                UserId = user.UserId,
                Success = true,
                Message = "User registered successfully"
            };
        }
    }
}
