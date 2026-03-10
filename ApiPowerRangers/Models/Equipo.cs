using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ApiPowerRangers.Models
{
    public class Equipo
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }   // _id MongoDB (AUTO)

        [Required(ErrorMessage = "El equipoId es obligatorio")]
        public int EquipoId { get; set; } // ID lógico

        [Required(ErrorMessage = "El nombre del equipo es obligatorio")]
        public string NombreEquipo { get; set; }

        [Required(ErrorMessage = "La temporada es obligatoria")]
        public string Temporada { get; set; }

        public bool Activo { get; set; } = true;
    }
}
