using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeServices.Domain.Entities
{
    public class AssetMaster
    {
        [Key]
        public Guid AssetMasterId { get; set; } = Guid.NewGuid();

        public string AssetTag { get; set; }
        [ForeignKey("AssetTypes")]
        public Guid AssetTypesId { get; set; }
        public string SerialNumber { get; set; }
        public string Modal { get; set; }
        public string Brand { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime WarrentyExpireDate { get; set; }
        public string VendorId { get; set; }
        public string Status { get; set; }
        public string Cost { get; set; }

        // Navigation
        public AssetTypes AssetTypes { get; set; }
    }
}
