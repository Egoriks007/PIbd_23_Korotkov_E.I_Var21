
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabWork1.Entities
{
    public class ProvidedService
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        public int DealId { get; internal set; }

        [Required]
        public int ServiceId { get; internal set; }

        [Required]
        public int Quantity { get; internal set; }

        [Required]
        [ForeignKey(nameof(DealId))]
        public Deal Deal { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(ServiceId))]
        public Service Service { get; set; } = null!;

        public ProvidedService()
        {
        }

        public static ProvidedService CreateElement(
            int id,
            int dealId,
            int serviceId,
            int quantity)
        {
            return new ProvidedService
            {
                Id = id,
                DealId = dealId,
                ServiceId = serviceId,
                Quantity = quantity
            };
        }
    }
}