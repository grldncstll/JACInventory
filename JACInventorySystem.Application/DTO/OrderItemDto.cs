using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.DTO
{
    public class OrderItemDto
    {
        public int ProductInventoryId { get; set; }
        public int Quantity { get; set; }
    }
}