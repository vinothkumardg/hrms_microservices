using AutoMapper;
using EmployeeServices.Application.Features.EmployeeDetails.Commands;
using EmployeeServices.Domain.Entities;
using EmployeeServices.Application.Features.EmployeeDetails.Schema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Application.Mapper
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            CreateMap<CreateEmployeeDetailsCommand, EmployeeDetails>().AfterMap((src, dest) =>
            {
                if(src.Employee is not null)
                {
                    //dest.EmployeeId = src.Employee.EmployeeId;
                    dest.EmployeeCode = src.Employee.EmployeeCode;
                    dest.FirstName = src.Employee.FirstName;
                    dest.LastName = src.Employee.LastName;
                    dest.MiddleName = src.Employee.MiddleName;
                    dest.DateOfBirth = src.Employee.DateOfBirth;
                    dest.Gender = src.Employee.Gender;
                    dest.Email = src.Employee.Email;
                    dest.PhoneNumber = src.Employee.PhoneNumber;
                    dest.HireDate = src.Employee.HireDate;
                    dest.JobTitle = src.Employee.JobTitle;
                    dest.DepartmentId = src.Employee.DepartmentId;
                    dest.Designation = src.Employee.Designation;
                    dest.EmployeeType = src.Employee.EmployeeType;
                    dest.ManagerId = src.Employee.ManagerId;
                    dest.AddressLine1 = src.Employee.AddressLine1;
                    dest.AddressLine2 = src.Employee.AddressLine2;
                    dest.City = src.Employee.City;
                    dest.State = src.Employee.State;
                    dest.Country = src.Employee.Country;
                    dest.PostalCode = src.Employee.PostalCode;
                    dest.isActive = src.Employee.isActive;  
                    dest.RegionName = src.Employee.RegionName;
                }
            }).ReverseMap();

            // Map entity to DTO and back
            CreateMap<EmployeeDetails, EmployeeDetailsDto>().ReverseMap();
        }
    }
}
