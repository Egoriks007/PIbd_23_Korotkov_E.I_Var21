
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LabWork1.Entities.Enums;

namespace LabWork1.Entities
{
    public class Client
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column(TypeName = "text")]
        public string FullName { get; internal set; } = string.Empty;

        [Required]
        [Column(TypeName = "text")]
        public string Phone { get; internal set; } = string.Empty;

        [Required]
        public ClientType Type { get; internal set; }

        public ICollection<Deal> Deals { get; set; }
            = new List<Deal>();

        public Client()
        {
        }

        public static Client CreateEntity(
            int id,
            string fullName,
            string phone,
            ClientType type)
        {
            return new Client
            {
                Id = id,
                FullName = fullName ?? string.Empty,
                Phone = phone ?? string.Empty,
                Type = type
            };
        }
    }
}