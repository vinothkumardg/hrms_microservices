using Employee.Persistence.PostgreSql;
using EmployeeServices.Application.Contracts.Persistence;

namespace EmployeeServices.Persistence.PostgreSql
{
    public class BaseWriterRepository<T> : IAsyncWriterRepository<T> where T : class
    {
        private readonly EmployeeWriterDbContext _employeeWriterDbContext;
        public BaseWriterRepository(EmployeeWriterDbContext employeeWriterDbContext)
        {
            _employeeWriterDbContext = employeeWriterDbContext;
        }
        public async Task<T> PostAsync(T Entity)
        {

            _employeeWriterDbContext.Set<T>().Add(Entity);
            await _employeeWriterDbContext.SaveChangesAsync();
            return Entity;
        }
    }
}
