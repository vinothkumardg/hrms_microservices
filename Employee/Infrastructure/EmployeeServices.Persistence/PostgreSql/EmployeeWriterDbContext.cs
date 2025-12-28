using Microsoft.EntityFrameworkCore;
using EmployeeServices.Domain.Entities;
using Employee.Persistence.PostgreSql.Builder;

namespace Employee.Persistence.PostgreSql
{
    public class EmployeeWriterDbContext : DbContext
    {
        public EmployeeWriterDbContext(DbContextOptions<EmployeeWriterDbContext> options)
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
