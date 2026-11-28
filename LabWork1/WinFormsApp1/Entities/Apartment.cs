
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LabWork1.Entities.Enums;

namespace LabWork1.Entities
{
    public class Apartment
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column(TypeName = "text")]
        public string Address { get; internal set; } = string.Empty;

        [Required]
        public double Area { get; internal set; }

        [Required]
        [Column(TypeName = "numeric(18,2)")]
        public decimal Price { get; internal set; }

        [Required]
        public RenovationType Renovation { get; internal set; }

        public ICollection<Deal> Deals { get; set; }
            = new List<Deal>();

        public Apartment()
        {
        }

        public static Apartment CreateEntity(
            int id,
            string address,
            double area,
            decimal price,
            RenovationType renovation)
        {
            return new Apartment
            {
                Id = id,
                Address = address ?? string.Empty,
                Area = area,
                Price = price,
                Renovation = renovation
            };
        }
    }
}