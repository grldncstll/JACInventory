using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Domain.Entities
{
    public class TransactionItem
    {
        public int Id { get; set; }
        public int TransactionHistoryId { get; set; }
        public TransactionHistory TransactionHistory { get; set; }
        public int ProductInventoryId { get; set; }
        public string PartName { get; set; }
        public decimal Price { get; set; }

        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
    }
}