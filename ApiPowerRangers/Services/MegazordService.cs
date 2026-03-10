using ApiPowerRangers.Models;
using MongoDB.Driver;

namespace ApiPowerRangers.Services
{
    public class MegazordService
    {
        private readonly IMongoCollection<Megazord> _megazords;

        public MegazordService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _megazords = database.GetCollection<Megazord>("Megazords");
        }

        // BUSCAR por equipo
        public async Task<Megazord?> GetByEquipoAsync(int equipoId) =>
            await _megazords.Find(m => m.EquipoId == equipoId).FirstOrDefaultAsync();

        // CREAR
        public async Task CreateAsync(Megazord megazord) =>
            await _megazords.InsertOneAsync(megazord);

        // ACTUALIZAR
        public async Task UpdateAsync(int equipoId, Megazord megazord) =>
            await _megazords.ReplaceOneAsync(
                m => m.EquipoId == equipoId,
                megazord
            );

        // ELIMINAR
        public async Task DeleteAsync(int equipoId) =>
            await _megazords.DeleteOneAsync(m => m.EquipoId == equipoId);
    }
}