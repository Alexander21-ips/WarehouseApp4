using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseData.Models
{
    public class Manufacturer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public Manufacturer() { }
        public Manufacturer(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}