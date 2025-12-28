using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.Persistence.PostgreSql.Builder
{
    public static class AuthBuilder
    {
        public static ModelBuilder BuildAuthPersistence(this ModelBuilder modelBuilder)
        {
            // PostgreSQL extension and collation
            modelBuilder.HasPostgresExtension("uuid-ossp");
            modelBuilder.HasAnnotation("Relational:Collation", "en_US.utf8");
            // User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();
                entity.Property(e => e.UserName).HasMaxLength(100);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.PasswordHash).HasMaxLength(256);
            });
            // RefreshToken entity
            modelBuilder.Entity<RefreshToken>(entity =>
            {
                entity.HasKey(e => e.RefreshTokenId);
                entity.Property(e => e.RefreshTokenId)
                      .HasColumnType("uuid")
                      .HasDefaultValueSql("uuid_generate_v4()")
                      .ValueGeneratedOnAdd();
                entity.Property(e => e.Token).HasMaxLength(512);
                entity.Property(e => e.UserId)
                      .HasColumnType("uuid");
            });
            return modelBuilder;
        }
    }
}
