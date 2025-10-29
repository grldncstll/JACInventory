using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace JACInventorySystem.Domain.Entities
{
    public class ProductInventory
    {
        public int Id { get; set; }

        [Required]
        public string PartName { get; set; } = null!;

        [Required]
        public string Category { get; set; } = null!;

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Price cannot be negative.")]
        public int Price { get; set; }

        [Required]
        public string Status { get; set; } = "In Stock";

        public DateTime? LastStockCheckDate { get; set; }

        public ICollection<Orders> Orders { get; set; } = new List<Orders>();
    }
}