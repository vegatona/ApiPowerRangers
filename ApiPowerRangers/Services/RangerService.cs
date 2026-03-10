using ApiPowerRangers.Models;
using MongoDB.Driver;

namespace ApiPowerRangers.Services
{
    public class RangerService
    {
        private readonly IMongoCollection<Ranger> _rangers;

        public RangerService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _rangers = database.GetCollection<Ranger>("Rangers");
        }

        // LISTAR por equipo
        public async Task<List<Ranger>> GetByEquipoAsync(int equipoId) =>
            await _rangers.Find(r => r.EquipoId == equipoId).ToListAsync();

        // BUSCAR por equipoId + rangerId
        public async Task<Ranger?> GetByIdAsync(int equipoId, int rangerId) =>
            await _rangers
                .Find(r => r.EquipoId == equipoId && r.RangerId == rangerId)
                .FirstOrDefaultAsync();

        // CREAR
        public async Task CreateAsync(Ranger ranger) =>
            await _rangers.InsertOneAsync(ranger);

        // ACTUALIZAR
        public async Task UpdateAsync(int equipoId, int rangerId, Ranger ranger) =>
            await _rangers.ReplaceOneAsync(
                r => r.EquipoId == equipoId && r.RangerId == rangerId,
                ranger
            );

        // ELIMINAR
        public async Task DeleteAsync(int equipoId, int rangerId) =>
            await _rangers.DeleteOneAsync(
                r => r.EquipoId == equipoId && r.RangerId == rangerId
            );
    }
}