
using Auth.Application.Contracts.Persistence;
using Auth.Domain.Entities;

namespace Auth.Persistence.PostgreSql
{
    public class AuthWriterRepository : BaseWriterRepository<User>, IAuthWriterRepository
    {
        private readonly AuthWriterDbContext _authWriterDbContext;
        public AuthWriterRepository(AuthWriterDbContext dbContext) 
            : base(dbContext) 
        {
            _authWriterDbContext = dbContext;
        }

        public async Task AddRefreshTokenAsync(RefreshToken token)
        {
            await _authWriterDbContext.Set<RefreshToken>().AddAsync(token);
            await _authWriterDbContext.SaveChangesAsync();
        }
    }
}
