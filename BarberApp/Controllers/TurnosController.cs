using BarberApp.Application.DTOs;
using BarberApp.Application.Interfaces;
using BarberApp.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BarberApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TurnosController : ControllerBase
    {
        private readonly ITurnoService _turnoService;

        public TurnosController(ITurnoService turnoService)
        {
            _turnoService = turnoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTurnos([FromQuery] int? barberoId, [FromQuery] DateTime? fecha)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var usuarioRol = User.FindFirst(ClaimTypes.Role).Value;

                List<Turno> turnos;

                if (usuarioRol == "Barbero" && barberoId.HasValue)
                {
                    turnos = await _turnoService.ObtenerTurnosPorBarberoAsync(
                        barberoId.Value,
                        fecha ?? DateTime.Today);
                }
                else
                {
                    turnos = await _turnoService.ObtenerTurnosPorClienteAsync(usuarioId);
                }

                return Ok(turnos);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CrearTurno([FromBody] CrearTurnoRequest request)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                request.ClienteId = usuarioId;

                var turno = await _turnoService.CrearTurnoAsync(request);
                return Ok(turno);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoTurnoDto estadoDto)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var turno = await _turnoService.CambiarEstadoTurnoAsync(id, estadoDto.Estado, estadoDto.NuevaPosicion);
                return Ok(turno);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
