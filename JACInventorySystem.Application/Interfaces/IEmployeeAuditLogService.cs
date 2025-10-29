using JACInventorySystem.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.Interfaces
{
    public interface IEmployeeAuditLogService
    {
        Task AddLogAsync(AuditLogDto logDto);
        Task<IEnumerable<AuditLogDto>> GetAllAsync();
        Task<IEnumerable<AuditLogDto>> GetFilteredLogsAsync(
            string? employeeName,
            string? actionType,
            DateTime? fromDate,
            DateTime? toDate);
    }
}
