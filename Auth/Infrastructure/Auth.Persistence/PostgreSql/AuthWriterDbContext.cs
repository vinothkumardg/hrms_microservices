using Auth.Domain.Entities;
using Auth.Persistence.PostgreSql.Builder;
using Microsoft.EntityFrameworkCore;

namespace Auth.Persistence.PostgreSql
{
    public class AuthWriterDbContext : DbContext
    {
        public AuthWriterDbContext(DbContextOptions<AuthWriterDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshToken { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            AuthBuilder.BuildAuthPersistence(modelBuilder);
        }
    }
}
