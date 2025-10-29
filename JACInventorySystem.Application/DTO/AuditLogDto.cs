using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.DTO
{
    public class AuditLogDto
    {
        public DateTime AuditDate { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
