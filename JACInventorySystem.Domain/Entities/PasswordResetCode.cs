using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Domain.Entities
{
    public class PasswordResetCode
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public int UserId { get; set; }
        public string Code { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public Guid? ResetToken { get; set; }
        public DateTime? ResetTokenExpiresAt { get; set; }
        public User? User { get; set; }
    }
}