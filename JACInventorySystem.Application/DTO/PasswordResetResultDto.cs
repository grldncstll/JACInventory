using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.DTO
{
    public class PasswordResetResultDto
    {
        public Guid ResetId { get; set; }
        public string MaskedEmail { get; set; } = string.Empty;
    }

}