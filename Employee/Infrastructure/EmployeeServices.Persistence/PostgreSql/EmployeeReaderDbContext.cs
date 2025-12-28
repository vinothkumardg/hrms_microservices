using Employee.Persistence.PostgreSql.Builder;
using EmployeeServices.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entities = EmployeeServices.Domain.Entities;

namespace Employee.Persistence.PostgreSql
{
    public class EmployeeReaderDBContext : DbContext
    {
        public EmployeeReaderDBContext(DbContextOptions<EmployeeReaderDBContext> options)
            : base(options)
        {
        }

        public DbSet<AssetCardDetails> AssetCardDetails { get; set; }
        public DbSet<AssetMaster> AssetMaster { get; set; }
        public DbSet<AssetTypes> AssetTypes { get; set; }
        public DbSet<BankDetails> BankDetails { get; set; }
        public DbSet<EmployeeDetails> EmployeeDetails { get; set; }
        public DbSet<FamilyDetails> FamilyDetails { get; set; }
        public DbSet<PassportDetails> PassportDetails { get; set; }
        public DbSet<VisaDetails> VisaDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity mappings here
            EmployeeBuilder.BuildEmployeePersistence(modelBuilder);
        }
    }
}
    
