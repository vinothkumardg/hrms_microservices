using Auth.Application.Contracts.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Auth.Persistence.PostgreSql
{
    public class BaseReaderRepository<T> : IAsyncReaderRepositry<T> where T : class
    {
        private readonly AuthReaderDBContext _authReaderDbContext;
        public BaseReaderRepository(AuthReaderDBContext authReaderDbContext)
        {
            _authReaderDbContext = authReaderDbContext;

        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate) =>
        _authReaderDbContext.Set<T>().AnyAsync(predicate);

        public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
        {
            return await _authReaderDbContext.Set<T>()
        .AsNoTracking()
        .FirstOrDefaultAsync(predicate);
        }
    }
}
