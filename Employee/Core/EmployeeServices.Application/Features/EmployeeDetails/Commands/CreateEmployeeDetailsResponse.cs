using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Application.Features.EmployeeDetails.Commands
{
    public class CreateEmployeeDetailsResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Guid EmployeeId { get; set; }
    }
}
