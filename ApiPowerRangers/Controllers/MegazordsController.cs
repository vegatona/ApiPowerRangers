using ApiPowerRangers.Models;
using ApiPowerRangers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiPowerRangers.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MegazordsController : ControllerBase
    {
        private readonly MegazordService _service;
        private readonly EquipoService _equipoService;

        public MegazordsController(MegazordService service, EquipoService equipoService)
        {
            _service = service;
            _equipoService = equipoService;
        }

        // CONSULTAR Megazord por equipo
        [HttpGet("equipo/{equipoId:int}")]
        public async Task<IActionResult> GetByEquipo(int equipoId)
        {
            var megazord = await _service.GetByEquipoAsync(equipoId);
            if (megazord == null)
                return NotFound(new { mensaje = "El equipo no tiene Megazord" });

            return Ok(megazord);
        }

        // CREAR
        [HttpPost]
        public async Task<IActionResult> Create(Megazord megazord)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // validar equipo
            var equipo = await _equipoService.GetByEquipoIdAsync(megazord.EquipoId);
            if (equipo == null)
                return BadRequest(new { mensaje = "El equipo no existe" });

            // validar 1 a 1
            var existente = await _service.GetByEquipoAsync(megazord.EquipoId);
            if (existente != null)
                return BadRequest(new { mensaje = "Este equipo ya tiene un Megazord" });

            await _service.CreateAsync(megazord);

            return Ok(new
            {
                mensaje = "Megazord registrado correctamente",
                megazord
            });
        }

        // EDITAR
        [HttpPut("{equipoId:int}")]
        public async Task<IActionResult> Update(int equipoId, Megazord megazord)
        {
            var existente = await _service.GetByEquipoAsync(equipoId);
            if (existente == null)
                return NotFound(new { mensaje = "Megazord no encontrado" });

            megazord.Id = existente.Id;
            megazord.EquipoId = equipoId;

            await _service.UpdateAsync(equipoId, megazord);

            return Ok(new { mensaje = "Megazord actualizado correctamente" });
        }

        // ELIMINAR
        [HttpDelete("{equipoId:int}")]
        public async Task<IActionResult> Delete(int equipoId)
        {
            var existente = await _service.GetByEquipoAsync(equipoId);
            if (existente == null)
                return NotFound(new { mensaje = "Megazord no encontrado" });

            await _service.DeleteAsync(equipoId);

            return Ok(new { mensaje = "Megazord eliminado correctamente" });
        }
    }
}