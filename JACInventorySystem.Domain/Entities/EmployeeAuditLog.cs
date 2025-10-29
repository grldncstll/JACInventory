using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Domain.Entities
{
    public class EmployeeAuditLog
    {
        public int Id { get; set; }
        public DateTime AuditDate { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
