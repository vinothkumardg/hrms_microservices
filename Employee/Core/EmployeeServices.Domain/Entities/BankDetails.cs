using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class BankDetails
    {
        [Key]
        public Guid BankDetailsId { get; set; } = Guid.NewGuid();
        [ForeignKey("Employee")]
        public Guid EmployeeId { get; set; }
        [MaxLength(250)]
        public string BankName { get; set; }
        [MaxLength(100)]
        public string BranchName { get; set; }
        [MaxLength(100)]
        public string AccountHolderName { get; set;}
        public string AccountNumber { get; set; }
        public string IFSCCode { get; set; }
        public string BranchCode { get; set; }
        public string AccountType { get; set;} = string.Empty;
        public string UPIID { get; set;} = string.Empty;
        public bool IsPrimaryAccount { get; set; }

        // Navigation
        public EmployeeDetails Employee { get; set; }
    }
}
