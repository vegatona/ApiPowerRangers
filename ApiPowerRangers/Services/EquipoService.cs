using ApiPowerRangers.Models;
using MongoDB.Driver;

namespace ApiPowerRangers.Services
{
    public class EquipoService
    {
        private readonly IMongoCollection<Equipo> _equipos;

        public EquipoService(IConfiguration config)
        {
            var client = new MongoClient(config["MongoDB:ConnectionString"]);
            var database = client.GetDatabase(config["MongoDB:DatabaseName"]);
            _equipos = database.GetCollection<Equipo>("Equipos");
        }

        // LISTAR
        public async Task<List<Equipo>> GetAsync() =>
            await _equipos.Find(_ => true).ToListAsync();

        // BUSCAR POR equipoId
        public async Task<Equipo?> GetByEquipoIdAsync(int equipoId) =>
            await _equipos.Find(e => e.EquipoId == equipoId).FirstOrDefaultAsync();

        // CREAR
        public async Task CreateAsync(Equipo equipo) =>
            await _equipos.InsertOneAsync(equipo);

        // ACTUALIZAR
        public async Task UpdateAsync(int equipoId, Equipo equipo) =>
            await _equipos.ReplaceOneAsync(e => e.EquipoId == equipoId, equipo);

        // ELIMINAR
        public async Task DeleteAsync(int equipoId) =>
            await _equipos.DeleteOneAsync(e => e.EquipoId == equipoId);
    }
}
