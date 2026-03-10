using ApiPowerRangers.Models;
using MongoDB.Driver;

namespace ApiPowerRangers.Services
{
    public class VillanoService
    {
        private readonly IMongoCollection<Villano> _villanos;

        public VillanoService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _villanos = database.GetCollection<Villano>("Villanos");
        }

        // TODOS los villanos
        public async Task<List<Villano>> GetAsync() =>
            await _villanos.Find(_ => true).ToListAsync();

        // Villanos por equipo
        public async Task<List<Villano>> GetByEquipoAsync(int equipoId) =>
            await _villanos.Find(v => v.EquipoId == equipoId).ToListAsync();

        // Villano por ID lógico
        public async Task<Villano?> GetByVillanoIdAsync(int villanoId) =>
            await _villanos.Find(v => v.VillanoId == villanoId).FirstOrDefaultAsync();

        // CREAR
        public async Task CreateAsync(Villano villano) =>
            await _villanos.InsertOneAsync(villano);

        // ACTUALIZAR
        public async Task UpdateAsync(int villanoId, Villano villano) =>
            await _villanos.ReplaceOneAsync(v => v.VillanoId == villanoId, villano);

        // ELIMINAR
        public async Task DeleteAsync(int villanoId) =>
            await _villanos.DeleteOneAsync(v => v.VillanoId == villanoId);
    }
}