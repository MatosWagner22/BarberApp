using BarberApp.Application.DTOs;
using BarberApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Application.Interfaces
{
    public interface ITurnoService
    {
        Task<Turno> CrearTurnoAsync(CrearTurnoRequest request);
        Task<Turno> CambiarEstadoTurnoAsync(int turnoId, string estado, int? nuevaPosicion = null);
        Task<List<Turno>> ObtenerTurnosPorBarberoAsync(int barberoId, DateTime fecha);
        Task<List<Turno>> ObtenerTurnosPorClienteAsync(int clienteId);
        Task ReorganizarTurnosAsync(int barberoId, DateTime fecha);
    }
}
