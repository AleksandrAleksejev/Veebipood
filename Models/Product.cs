using System;
using System.ComponentModel.DataAnnotations;

namespace Veebipood.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int StockQuantity { get; internal set; }
    }
}
