
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LabWork1.Entities
{
    public class Deal
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        public int ClientId { get; internal set; }

        [Required]
        public int ApartmentId { get; internal set; }

        [Required]
        public DateTime DealDate { get; internal set; }

        [Required]
        [Column(TypeName = "numeric(18,2)")]
        public decimal TotalAmount { get; internal set; }

        [Required]
        [ForeignKey(nameof(ClientId))]
        public Client Client { get; set; } = null!;

        [Required]
        [ForeignKey(nameof(ApartmentId))]
        public Apartment Apartment { get; set; } = null!;

        public ICollection<ProvidedService> ProvidedServices { get; set; }
            = new List<ProvidedService>();

        public Deal()
        {
        }

        public static Deal CreateOperation(
    int id,
    int clientId,
    int apartmentId,
    decimal totalAmount,
    DateTime dealDate)
        {
            return new Deal
            {
                Id = id,
                ClientId = clientId,
                ApartmentId = apartmentId,
                TotalAmount = totalAmount,

                // Дату сделки храним как UTC-полночь.
                // Так календарный день не смещается из-за часового пояса.
                DealDate = DateTime.SpecifyKind(
                    dealDate.Date,
                    DateTimeKind.Utc)
            };
        }
    }
}