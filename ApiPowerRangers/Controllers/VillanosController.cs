using ApiPowerRangers.Models;
using ApiPowerRangers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPowerRangers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VillanosController : ControllerBase
    {
        private readonly VillanoService _villanoService;
        private readonly EquipoService _equipoService;

        public VillanosController(VillanoService villanoService, EquipoService equipoService)
        {
            _villanoService = villanoService;
            _equipoService = equipoService;
        }

        // LISTAR todos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var villanos = await _villanoService.GetAsync();
            return Ok(villanos);
        }

        // LISTAR por equipo
        [HttpGet("equipo/{equipoId:int}")]
        public async Task<IActionResult> GetByEquipo(int equipoId)
        {
            var villanos = await _villanoService.GetByEquipoAsync(equipoId);

            if (villanos.Count == 0)
                return NotFound(new { mensaje = "Este equipo no tiene villanos registrados" });

            return Ok(villanos);
        }

        // CREAR
        [HttpPost]
        public async Task<IActionResult> Create(Villano villano)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validar equipo
            var equipo = await _equipoService.GetByEquipoIdAsync(villano.EquipoId);
            if (equipo == null)
                return BadRequest(new { mensaje = "El equipo no existe" });

            // Validar villanoId único
            var existente = await _villanoService.GetByVillanoIdAsync(villano.VillanoId);
            if (existente != null)
                return BadRequest(new { mensaje = "El villanoId ya existe" });

            await _villanoService.CreateAsync(villano);

            return Ok(new
            {
                mensaje = "Villano registrado correctamente",
                villano
            });
        }

        // EDITAR
        [HttpPut("{villanoId:int}")]
        public async Task<IActionResult> Update(int villanoId, Villano villano)
        {
            var existente = await _villanoService.GetByVillanoIdAsync(villanoId);
            if (existente == null)
                return NotFound(new { mensaje = "Villano no encontrado" });

            villano.Id = existente.Id;
            villano.VillanoId = villanoId;

            await _villanoService.UpdateAsync(villanoId, villano);

            return Ok(new { mensaje = "Villano actualizado correctamente" });
        }

        // ELIMINAR
        [HttpDelete("{villanoId:int}")]
        public async Task<IActionResult> Delete(int villanoId)
        {
            var existente = await _villanoService.GetByVillanoIdAsync(villanoId);
            if (existente == null)
                return NotFound(new { mensaje = "Villano no encontrado" });

            await _villanoService.DeleteAsync(villanoId);

            return Ok(new { mensaje = "Villano eliminado correctamente" });
        }
    }
}