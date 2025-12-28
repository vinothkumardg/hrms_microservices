using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class PassportDetails
    {
        [Key]
        public Guid PassportDetailsId { get; set; } = Guid.NewGuid();
        [ForeignKey("Employee")]
        public Guid EmployeeId { get; set; }
        public string PassportNumber { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string PlaceOfIssue { get; set; }
        public string CountryOfIssue { get; set; }
        public bool IsActive { get; set; }

        // Navigation
        public EmployeeDetails Employee { get; set; }
    }
}
