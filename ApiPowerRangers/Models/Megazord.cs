using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace ApiPowerRangers.Models
{
    public class Megazord
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }   // _id MongoDB (AUTO)

        [Required(ErrorMessage = "El megazordId es obligatorio")]
        public int MegazordId { get; set; }

        [Required(ErrorMessage = "El nombre del Megazord es obligatorio")]
        public string NombreMegazord { get; set; }

        [Required(ErrorMessage = "El equipoId es obligatorio")]
        public int EquipoId { get; set; }   // RELACIÓN 1-1

        [Range(0, 300, ErrorMessage = "El poder debe estar entre 0 y 300")]
        public int Poder { get; set; }

        public bool Activo { get; set; } = true;
    }
}