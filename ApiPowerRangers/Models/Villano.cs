using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ApiPowerRangers.Models
{
    public class Villano
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; } // _id MongoDB (AUTO)

        [Required(ErrorMessage = "El villanoId es obligatorio")]
        public int VillanoId { get; set; }

        [Required(ErrorMessage = "El nombre del villano es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El equipoId es obligatorio")]
        public int EquipoId { get; set; } // RELACIÓN 1 - MUCHOS

        [Range(1, 300, ErrorMessage = "El nivel de poder debe estar entre 1 y 300")]
        public int Poder { get; set; }

        public bool Vivo { get; set; } = true;
    }
}