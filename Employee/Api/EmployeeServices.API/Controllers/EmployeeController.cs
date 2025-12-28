using EmployeeServices.Application.Features.EmployeeDetails.Commands;
using EmployeeServices.Application.Features.EmployeeDetails.Queries.ListEmployeeDetails;
using EmployeeServices.Application.Features.EmployeeDetails.Schema;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeServices.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("getAllEmployees")]
        public async Task<ActionResult<IEnumerable<EmployeeDetailsDto>>> GetEmployeeDetails()
        {
            var result = await _mediator.Send(new ListEmployeeDetailsQuery());
            if (result == null)
                return NotFound("No employee details found.");

            return Ok(result);
        }


        [HttpPost]
        [Route("employees")]
        public async Task<CreateEmployeeDetailsResponse> AddEmployees([FromBody] CreateEmployeeDetailsCommand request)
        {
            var res = await _mediator.Send(request);
            return res;
        }
    }
}
