
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabWork1.Entities
{
    public class Service
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column(TypeName = "text")]
        public string Name { get; internal set; } = string.Empty;

        [Required]
        [Column(TypeName = "numeric(18,2)")]
        public decimal Cost { get; internal set; }

        public ICollection<ProvidedService> ProvidedServices { get; set; }
            = new List<ProvidedService>();

        public Service()
        {
        }

        public static Service CreateEntity(
            int id,
            string name,
            decimal cost)
        {
            return new Service
            {
                Id = id,
                Name = name ?? string.Empty,
                Cost = cost
            };
        }
    }
}