using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class EmployeeDetails
    {
        [Key]
        public Guid EmployeeId { get; set; } = Guid.NewGuid();
        public string EmployeeCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }
        public string JobTitle { get; set; }
        public string DepartmentId { get; set; }
        public string Designation { get; set; }
        public string EmployeeType { get; set; }
        public Guid ManagerId { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public bool isActive { get; set; }
        public bool RegionName { get; set; }

        // Navigation collections
        public ICollection<AssetCardDetails> AssetCardDetails { get; set; }
        public ICollection<BankDetails> BankDetails { get; set; }
        public ICollection<FamilyDetails> FamilyDetails { get; set; }
        public ICollection<PassportDetails> PassportDetails { get; set; }
        public ICollection<VisaDetails> VisaDetails { get; set; }
        public ICollection<AssetMaster> AssetMaster { get; set; }
    }
}
