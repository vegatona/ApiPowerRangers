using ApiPowerRangers.Models;
using ApiPowerRangers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPowerRangers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquiposController : ControllerBase
    {
        private readonly EquipoService _service;

        public EquiposController(EquipoService service)
        {
            _service = service;
        }

        // LISTAR
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAsync());
        }

        // BUSCAR POR equipoId
        [HttpGet("{equipoId:int}")]
        public async Task<IActionResult> Get(int equipoId)
        {
            var equipo = await _service.GetByEquipoIdAsync(equipoId);
            if (equipo == null)
                return NotFound(new { mensaje = "Equipo no encontrado" });

            return Ok(equipo);
        }

        // CREAR
        [HttpPost]
        public async Task<IActionResult> Create(Equipo equipo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existe = await _service.GetByEquipoIdAsync(equipo.EquipoId);
            if (existe != null)
                return BadRequest(new { mensaje = "Ya existe un equipo con ese equipoId" });

            await _service.CreateAsync(equipo);

            return Ok(new
            {
                mensaje = "Equipo creado correctamente",
                equipo
            });
        }

        // EDITAR
        [HttpPut("{equipoId:int}")]
        public async Task<IActionResult> Update(int equipoId, Equipo equipo)
        {
            var existente = await _service.GetByEquipoIdAsync(equipoId);
            if (existente == null)
                return NotFound(new { mensaje = "Equipo no encontrado" });

            equipo.Id = existente.Id; // conserva el _id
            equipo.EquipoId = equipoId;

            await _service.UpdateAsync(equipoId, equipo);

            return Ok(new { mensaje = "Equipo actualizado correctamente" });
        }

        // ELIMINAR
        [HttpDelete("{equipoId:int}")]
        public async Task<IActionResult> Delete(int equipoId)
        {
            var equipo = await _service.GetByEquipoIdAsync(equipoId);
            if (equipo == null)
                return NotFound(new { mensaje = "Equipo no encontrado" });

            await _service.DeleteAsync(equipoId);

            return Ok(new { mensaje = "Equipo eliminado correctamente" });
        }
    }
}
