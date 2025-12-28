using EmployeeServices.Application.Features.EmployeeDetails.Schema;
using System.Collections.Generic;

namespace EmployeeServices.Application.Features.EmployeeDetails.Queries.ListEmployeeDetails
{
    public class ListEmployeeDetailsResponse
    {
        public List<EmployeeDetailsDto> ListEmployeeDetails { get; set; } = new List<EmployeeDetailsDto>();
    }
}
