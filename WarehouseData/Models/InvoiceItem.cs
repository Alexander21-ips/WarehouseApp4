using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseData.Models
{
    public class InvoiceItem
    {
        private static int _nextId = 1;

        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string ProductArticle { get; set; } = "";
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public InvoiceItem()
        {
            Id = _nextId++;
        }

        public InvoiceItem(string article, string name, int quantity, decimal price) : this()
        {
            ProductArticle = article;
            ProductName = name;
            Quantity = quantity;
            Price = price;
        }
    }
}
