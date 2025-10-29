using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JACInventorySystem.Application.DTO;
using JACInventorySystem.Domain.Entities;

namespace JACInventorySystem.Application.Interfaces
{
    public interface ITransactionHistoryService
    {
        Task<TransactionHistory> CreateAsync(List<Orders> placedOrders);
        Task<List<TransactionHistory>> GetAllAsync();
        Task<TransactionHistory> GetByIdAsync(int id);
        Task<List<TransactionHistory>> GetByDateAsync(DateTime date);
    }
}