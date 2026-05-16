using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseData.Models
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public Supplier() { }
        public Supplier(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}