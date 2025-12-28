using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class FamilyDetails
    {
        [Key]
        public Guid FamilyDetailsId { get; set; } = Guid.NewGuid();
        [ForeignKey("Employee")]
        public Guid EmployeeId { get; set; }
        public string Relation { get; set; }
        [MaxLength(200)]
        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        [MaxLength(100)]
        public string Email { get; set; }
        public string Address { get; set; }
        public bool IsDependent { get; set; }
        [MaxLength(50)]
        public string Gender { get; set; }

        // Navigation
        public EmployeeDetails Employee { get; set; }
    }
}
