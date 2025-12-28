using Auth.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Auth.Domain.Entities
{
    public class User
    {
        [Key]
        public Guid UserId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string UserName { get; set; }

        [Required, MaxLength(200)]
        public string Email { get; set; }

        public byte[] PasswordHash { get; set; }
        public byte[] PasswordSalt { get; set; }

        [MaxLength(15)]
        public string PhoneNumber { get; set; }

        public Role Role { get; set; }

        public string EmployeeId { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<RefreshToken> RefreshTokens { get; set; }
    }

}
