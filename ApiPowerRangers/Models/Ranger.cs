using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ApiPowerRangers.Models
{
    public class Ranger
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }   // _id MongoDB (AUTO)

        [Required(ErrorMessage = "El rangerId es obligatorio")]
        public int RangerId { get; set; } // Único POR equipo

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El color es obligatorio")]
        public string Color { get; set; }

        public string Zord { get; set; }

        public string Tipo { get; set; } // Líder, Soporte, etc.

        [Range(0, 100, ErrorMessage = "El poder debe estar entre 0 y 100")]
        public int Poder { get; set; }

        [Required(ErrorMessage = "El equipoId es obligatorio")]
        public int EquipoId { get; set; } // RELACIÓN

        public bool Activo { get; set; } = true;
    }
}
