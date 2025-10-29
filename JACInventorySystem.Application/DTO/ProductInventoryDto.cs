using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JACInventorySystem.Application.DTO
{
    public class ProductInventoryDto
    {
        public int Id { get; set; }
        public string PartName { get; set; } = null!;
        public string Category { get; set; } = null!;
        public int Stock { get; set; }
        public int Price { get; set; }
        public string Status { get; set; } = "In Stock";
    }
}