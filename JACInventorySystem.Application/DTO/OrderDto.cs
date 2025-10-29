using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.DTO
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int ProductInventoryId { get; set; }
        public string PartName { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
    }
}