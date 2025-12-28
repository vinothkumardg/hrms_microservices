using Auth.Domain.Entities;
using Auth.Persistence.PostgreSql.Builder;
using Microsoft.EntityFrameworkCore;

namespace Auth.Persistence.PostgreSql
{
    public class AuthReaderDBContext : DbContext
    {
        public AuthReaderDBContext(DbContextOptions<AuthReaderDBContext> options)
            : base(options)
        {
            
        }   

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure your entity mappings here
            AuthBuilder.BuildAuthPersistence(modelBuilder);
        }
    }
}
