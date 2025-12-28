using Auth.Application.Contracts.Persistence;

namespace Auth.Persistence.PostgreSql
{
    public class BaseWriterRepository<T> : IAsyncWriterRepository<T> where T : class
    {
        private readonly AuthWriterDbContext _authWriterDbContext;
        public BaseWriterRepository(AuthWriterDbContext authWriterDbContext)
        {
            _authWriterDbContext = authWriterDbContext;
        }

        public async Task<T> AddAsync(T Entity)
        {
            _authWriterDbContext.Set<T>().Add(Entity);
            await _authWriterDbContext.SaveChangesAsync();
            return Entity;
        }

        public async Task<T> PostAsync(T Entity)
        {
            _authWriterDbContext.Set<T>().Add(Entity);
            await _authWriterDbContext.SaveChangesAsync();
            return Entity;
        }
    }
}
