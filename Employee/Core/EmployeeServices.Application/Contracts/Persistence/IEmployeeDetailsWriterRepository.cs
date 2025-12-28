using EmployeeServices.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Application.Contracts.Persistence
{
    public interface IEmployeeDetailsWriterRepository : IAsyncWriterRepository<EmployeeDetails>
    {

    }
}
