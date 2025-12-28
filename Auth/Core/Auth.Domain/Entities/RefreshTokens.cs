using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auth.Domain.Entities
{
    public class RefreshToken
    {
        [Key]
        public Guid RefreshTokenId { get; set; } = Guid.NewGuid();

        [Required]
        public string Token { get; set; }

        public DateTime ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }

        [MaxLength(200)]
        public string? CreatedByIp { get; set; }

        [MaxLength(200)]
        public string? RevokedByIp { get; set; }

        public string? ReplacedByToken { get; set; }

        // Foreign Key - User
        [ForeignKey("UserId")]
        public Guid UserId { get; set; }
        public User User { get; set; }
    }

}
