using Auth.Domain.Entities;

namespace Auth.Application.Contracts.Persistence
{
    public interface IAuthWriterRepository : IAsyncWriterRepository<User>
    {
        Task AddRefreshTokenAsync(RefreshToken token);
    }
}
