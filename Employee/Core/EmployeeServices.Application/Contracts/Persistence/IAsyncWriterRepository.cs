using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Application.Contracts.Persistence
{
    public interface IAsyncWriterRepository <T> where T : class 
    {
        Task<T> PostAsync(T Entity);
    }
}
