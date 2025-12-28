
using Auth.Application.Contracts.Persistence;
using Auth.Domain.Entities;

namespace Auth.Persistence.PostgreSql
{
    public class AuthReaderRepository : BaseReaderRepository<User>, IAuthReaderRepository
    {
        public AuthReaderRepository(AuthReaderDBContext authReaderDBContext) 
            : base(authReaderDBContext)
        {
            
        }

        public Task<bool> ExistsByEmail(string email)
        {
            return AnyAsync(u => u.Email == email);
        }
        
    }
}
