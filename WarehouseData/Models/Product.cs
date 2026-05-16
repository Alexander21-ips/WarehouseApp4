using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseData.Models
{
    public class Product
    {
        private static int _nextId = 1;

        public int Id { get; set; }
        public string Article { get; set; } = "";
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Manufacturer { get; set; } = "";
        public string Supplier { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string? PhotoPath { get; set; }

        public string? Description { get; set; } = "";

        public Product()
        {
            Id = _nextId++;
        }

        public Product(string article, string name, string category, string manufacturer,
                       string supplier, decimal price, int quantity) : this()
        {
            Article = article;
            Name = name;
            Category = category;
            Manufacturer = manufacturer;
            Supplier = supplier;
            Price = price;
            StockQuantity = quantity;
        }
    }
}