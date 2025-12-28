using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class AssetTypes
    {
        [Key]
        public Guid AssetTypesId { get; set; } = Guid.NewGuid();
        [MaxLength(100)]
        public string AssetTypeName { get; set; }
        [MaxLength(100)]
        public string Category { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
