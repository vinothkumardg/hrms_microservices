
namespace Auth.Application.Contracts.Persistence
{
    public interface IAsyncWriterRepository<T> where T : class
    {
        Task<T> PostAsync(T Entity);

        Task<T> AddAsync(T Entity);
    }
}
