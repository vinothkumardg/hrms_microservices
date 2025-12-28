
using System.Linq.Expressions;

namespace Auth.Application.Contracts.Persistence
{
    public interface IAsyncReaderRepositry<T> where T : class
    {
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<T?> GetAsync(Expression<Func<T, bool>> predicate);
    }
}
