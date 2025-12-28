using EmployeeServices.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Employee.Persistence.PostgreSql.Builder
{
    public static class EmployeeBuilder
    {
        public static ModelBuilder BuildEmployeePersistence(this ModelBuilder modelBuilder)
        {
            // PostgreSQL extension and collation
            modelBuilder.HasPostgresExtension("uuid-ossp");
            modelBuilder.HasAnnotation("Relational:Collation", "en_US.utf8");

            // Employee entity
            modelBuilder.Entity<EmployeeDetails>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);
                entity.Property(e => e.EmployeeId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.EmployeeCode).HasMaxLength(12);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                entity.Property(e => e.MiddleName).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(15);
                entity.Property(e => e.JobTitle).HasMaxLength(100);
                entity.Property(e => e.DepartmentId).HasMaxLength(50);
                entity.Property(e => e.Designation).HasMaxLength(100);
                entity.Property(e => e.EmployeeType).HasMaxLength(50);
                entity.Property(e => e.AddressLine1).HasMaxLength(200);
                entity.Property(e => e.AddressLine2).HasMaxLength(200);
                entity.Property(e => e.City).HasMaxLength(100);
                entity.Property(e => e.State).HasMaxLength(100);
                entity.Property(e => e.Country).HasMaxLength(100);
                entity.Property(e => e.PostalCode).HasMaxLength(20);
            });

            // AssetCardDetails
            modelBuilder.Entity<AssetCardDetails>(entity =>
            {
                entity.HasKey(e => e.AssetCardDetailsId);
                entity.Property(e => e.AssetCardDetailsId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.CardNumber).HasMaxLength(50);
                entity.Property(e => e.CardType).HasMaxLength(50);
                entity.Property(e => e.IssuedBy).HasMaxLength(100);
                entity.Property(e => e.Reason).HasMaxLength(250);
                entity.Property(e => e.AccessLevel).HasMaxLength(50);
            });

            // AssetMaster
            modelBuilder.Entity<AssetMaster>(entity =>
            {
                entity.HasKey(e => e.AssetMasterId);
                entity.Property(e => e.AssetMasterId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.AssetTag).HasMaxLength(100);
                entity.Property(e => e.SerialNumber).HasMaxLength(100);
                entity.Property(e => e.Modal).HasMaxLength(100);
                entity.Property(e => e.Brand).HasMaxLength(100);
                entity.Property(e => e.VendorId).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(50);
                entity.Property(e => e.Cost).HasMaxLength(50);
            });

            // AssetTypes
            modelBuilder.Entity<AssetTypes>(entity =>
            {
                entity.HasKey(e => e.AssetTypesId);
                entity.Property(e => e.AssetTypesId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.AssetTypeName).HasMaxLength(100);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(250);
            });

            // BankDetails
            modelBuilder.Entity<BankDetails>(entity =>
            {
                entity.HasKey(e => e.BankDetailsId);
                entity.Property(e => e.BankDetailsId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.BankName).HasMaxLength(250);
                entity.Property(e => e.BranchName).HasMaxLength(100);
                entity.Property(e => e.AccountHolderName).HasMaxLength(100);
                entity.Property(e => e.AccountNumber).HasMaxLength(50);
                entity.Property(e => e.IFSCCode).HasMaxLength(20);
                entity.Property(e => e.BranchCode).HasMaxLength(20);
                entity.Property(e => e.AccountType).HasMaxLength(50);
                entity.Property(e => e.UPIID).HasMaxLength(100);

                // relationship
                entity.HasOne(b => b.Employee)
                      .WithMany(e => e.BankDetails)
                      .HasForeignKey(b => b.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // FamilyDetails
            modelBuilder.Entity<FamilyDetails>(entity =>
            {
                entity.HasKey(e => e.FamilyDetailsId);
                entity.Property(e => e.FamilyDetailsId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Relation).HasMaxLength(50);
                entity.Property(e => e.FullName).HasMaxLength(200);
                entity.Property(e => e.ContactNumber).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Address).HasMaxLength(250);
                entity.Property(e => e.Gender).HasMaxLength(50);

                entity.HasOne(f => f.Employee)
                      .WithMany(e => e.FamilyDetails)
                      .HasForeignKey(f => f.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // PassportDetails
            modelBuilder.Entity<PassportDetails>(entity =>
            {
                entity.HasKey(e => e.PassportDetailsId);
                entity.Property(e => e.PassportDetailsId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.PassportNumber).HasMaxLength(50);
                entity.Property(e => e.PlaceOfIssue).HasMaxLength(100);
                entity.Property(e => e.CountryOfIssue).HasMaxLength(100);

                entity.HasOne(p => p.Employee)
                      .WithMany(e => e.PassportDetails)
                      .HasForeignKey(p => p.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // VisaDetails
            modelBuilder.Entity<VisaDetails>(entity =>
            {
                entity.HasKey(e => e.VisaDetailsId);
                entity.Property(e => e.VisaDetailsId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.VisaType).HasMaxLength(50);
                entity.Property(e => e.VisaNumber).HasMaxLength(50);
                entity.Property(e => e.CountryOfIssue).HasMaxLength(100);

                entity.HasOne(v => v.Employee)
                      .WithMany(e => e.VisaDetails)
                      .HasForeignKey(v => v.EmployeeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(v => v.PassportDetails)
                      .WithMany()
                      .HasForeignKey(v => v.PassportDetailsId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            return modelBuilder;
        }

    }
}
