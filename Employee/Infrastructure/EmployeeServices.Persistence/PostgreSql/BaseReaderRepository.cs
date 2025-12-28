using Employee.Persistence.PostgreSql;
using EmployeeServices.Application.Contracts.Persistence;

namespace EmployeeServices.Persistence.PostgreSql
{
    public class BaseReaderRepository<T> : IAsyncReaderRepositry<T> where T : class
    {
        private readonly EmployeeReaderDBContext _employeeReaderDbContext;
        public BaseReaderRepository(EmployeeReaderDBContext employeeReaderDbContext)
        {
            _employeeReaderDbContext = employeeReaderDbContext;
        }
        public async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await Task.FromResult(_employeeReaderDbContext.Set<T>().ToList());
        }
        public async Task<T> GetByIdAsync(int id)
        {
            var entity = await _employeeReaderDbContext.Set<T>().FindAsync(id);
            return entity!;
        }
    }
}
