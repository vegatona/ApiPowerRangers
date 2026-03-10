using ApiPowerRangers.Models;
using ApiPowerRangers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPowerRangers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RangersController : ControllerBase
    {
        private readonly RangerService _service;
        private readonly EquipoService _equipoService;

        public RangersController(RangerService service, EquipoService equipoService)
        {
            _service = service;
            _equipoService = equipoService;
        }

        // LISTAR por equipo
        [HttpGet("equipo/{equipoId:int}")]
        public async Task<IActionResult> GetByEquipo(int equipoId)
        {
            return Ok(await _service.GetByEquipoAsync(equipoId));
        }

        // BUSCAR ranger
        [HttpGet("{equipoId:int}/{rangerId:int}")]
        public async Task<IActionResult> Get(int equipoId, int rangerId)
        {
            var ranger = await _service.GetByIdAsync(equipoId, rangerId);
            if (ranger == null)
                return NotFound(new { mensaje = "Ranger no encontrado" });

            return Ok(ranger);
        }

        // CREAR
        [HttpPost]
        public async Task<IActionResult> Create(Ranger ranger)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // validar equipo
            var equipo = await _equipoService.GetByEquipoIdAsync(ranger.EquipoId);
            if (equipo == null)
                return BadRequest(new { mensaje = "El equipo no existe" });

            // validar rangerId único por equipo
            var existe = await _service.GetByIdAsync(ranger.EquipoId, ranger.RangerId);
            if (existe != null)
                return BadRequest(new { mensaje = "Ya existe un ranger con ese ID en el equipo" });

            await _service.CreateAsync(ranger);

            return Ok(new
            {
                mensaje = "Ranger agregado correctamente",
                ranger
            });
        }

        // EDITAR
        [HttpPut("{equipoId:int}/{rangerId:int}")]
        public async Task<IActionResult> Update(int equipoId, int rangerId, Ranger ranger)
        {
            var existente = await _service.GetByIdAsync(equipoId, rangerId);
            if (existente == null)
                return NotFound(new { mensaje = "Ranger no encontrado" });

            ranger.Id = existente.Id;
            ranger.EquipoId = equipoId;
            ranger.RangerId = rangerId;

            await _service.UpdateAsync(equipoId, rangerId, ranger);

            return Ok(new { mensaje = "Ranger actualizado correctamente" });
        }

        // ELIMINAR
        [HttpDelete("{equipoId:int}/{rangerId:int}")]
        public async Task<IActionResult> Delete(int equipoId, int rangerId)
        {
            var ranger = await _service.GetByIdAsync(equipoId, rangerId);
            if (ranger == null)
                return NotFound(new { mensaje = "Ranger no encontrado" });

            await _service.DeleteAsync(equipoId, rangerId);

            return Ok(new { mensaje = "Ranger eliminado correctamente" });
        }
    }
}