using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace WarehouseData.Models
{
    public class Invoice
    {
        private static int _nextId = 1;

        public int Id { get; set; }
        public string Number { get; set; } = "";
        public DateTime Date { get; set; }
        public string Type { get; set; } = "";
        public int WarehouseId { get; set; }
        public string Status { get; set; } = "Черновик";
        public string Comment { get; set; } = "";

        public ObservableCollection<InvoiceItem> Items { get; set; }

        public Invoice()
        {
            Id = _nextId++;
            Items = new ObservableCollection<InvoiceItem>();
            Date = DateTime.Now;
            Number = GenerateNumber();
        }

        private string GenerateNumber()
        {
            return $"Н-{Id:0000}";
        }

        public Invoice(string type, int warehouseId) : this()
        {
            Type = type;
            WarehouseId = warehouseId;
            Status = "Черновик";
        }
    }
}
