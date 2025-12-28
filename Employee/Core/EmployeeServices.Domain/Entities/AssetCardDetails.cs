using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class AssetCardDetails
    {
        [Key]
        public Guid AssetCardDetailsId { get; set; } = Guid.NewGuid();
        [ForeignKey("Employee")]
        public Guid EmployeeId { get; set; }
        public string CardNumber { get; set; }
        public string CardType { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string IssuedBy { get; set; }
        public string Reason { get; set; }
        public string AccessLevel { get; set; }

        // Navigation
        public EmployeeDetails Employee { get; set; }
    }
}
