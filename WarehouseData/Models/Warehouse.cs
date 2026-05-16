using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http.Headers;
using System.Numerics;

namespace WarehouseData.Models
{
    public class Warehouse
    {
        private static int _nextId = 1;

        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";

        public int OrganizationId { get; set; }

        public ObservableCollection<Product> Products { get; set; }

        public Warehouse()
        {
            Id = _nextId++;
            Products = new ObservableCollection<Product>();
        }

        public Warehouse(string name, string address, int organizationId) : this()
        {
            Name = name;
            Address = address;
            OrganizationId = organizationId;
        }
    }
}