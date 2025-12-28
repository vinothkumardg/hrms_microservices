using Employee.Persistence.PostgreSql;
using EmployeeServices.Application.Contracts.Persistence;
using EmployeeServices.Domain.Entities;

namespace EmployeeServices.Persistence.PostgreSql
{
    public class EmployeeDetailsReaderRepository : BaseReaderRepository<EmployeeDetails>, IEmployeeDetailsReaderRepository
    {
        public EmployeeDetailsReaderRepository(EmployeeReaderDBContext employeeReaderDBContext) 
            : base(employeeReaderDBContext)
        {
            
        }
    }
}
