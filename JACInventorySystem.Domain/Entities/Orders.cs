using System;
using System.ComponentModel.DataAnnotations;

namespace JACInventorySystem.Domain.Entities
{
    public class Orders
    {
        public int Id { get; set; }
        public int ProductInventoryId { get; set; }
        public string PartName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public ProductInventory? ProductInventory { get; set; }

    }
}