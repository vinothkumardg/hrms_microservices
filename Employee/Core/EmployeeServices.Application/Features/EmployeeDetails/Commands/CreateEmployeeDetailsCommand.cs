using EmployeeServices.Application.Features.EmployeeDetails.Schema;
using MediatR;

namespace EmployeeServices.Application.Features.EmployeeDetails.Commands
{
    public class CreateEmployeeDetailsCommand : IRequest<CreateEmployeeDetailsResponse>
    {
        public EmployeeDetailsDto Employee { get; set; }
    }
}
