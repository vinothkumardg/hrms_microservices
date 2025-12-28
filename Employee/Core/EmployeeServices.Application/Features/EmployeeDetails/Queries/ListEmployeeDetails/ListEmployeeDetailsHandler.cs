using AutoMapper;
using EmployeeServices.Application.Contracts.Persistence;
using EmployeeServices.Application.Features.EmployeeDetails.Schema;
using MediatR;

namespace EmployeeServices.Application.Features.EmployeeDetails.Queries.ListEmployeeDetails
{
    public class ListEmployeeDetailsHandler : IRequestHandler<ListEmployeeDetailsQuery, ListEmployeeDetailsResponse>
    {
        private readonly IEmployeeDetailsReaderRepository _employeeDetailsReaderRepository;
        private readonly IMapper _mapper;
        public ListEmployeeDetailsHandler(IEmployeeDetailsReaderRepository employeeDetailsReaderRepository, IMapper mapper)
        {
            _employeeDetailsReaderRepository = employeeDetailsReaderRepository;
            _mapper = mapper;
        }
        public async Task<ListEmployeeDetailsResponse> Handle(ListEmployeeDetailsQuery request, CancellationToken cancellationToken)
        {
            var entities = await _employeeDetailsReaderRepository.GetAllAsync();
            var dtos = _mapper.Map<List<EmployeeDetailsDto>>(entities);

            return new ListEmployeeDetailsResponse
            {
                ListEmployeeDetails = dtos
            };
        }
    }
}
