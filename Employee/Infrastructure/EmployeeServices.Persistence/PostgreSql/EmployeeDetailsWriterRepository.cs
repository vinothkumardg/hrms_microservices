using Employee.Persistence.PostgreSql;
using EmployeeServices.Application.Contracts.Persistence;
using EmployeeServices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Persistence.PostgreSql
{
    public class EmployeeDetailsWriterRepository : BaseWriterRepository<EmployeeDetails>, IEmployeeDetailsWriterRepository
    {
        public EmployeeDetailsWriterRepository(EmployeeWriterDbContext dbContext) 
            : base(dbContext) 
        {

        }
    }
}
