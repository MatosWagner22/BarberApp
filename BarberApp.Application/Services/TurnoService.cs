using BarberApp.Application.DTOs;
using BarberApp.Application.Interfaces;
using BarberApp.Domain.Entities;
using BarberApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Application.Services
{
    public class TurnoService : ITurnoService
    {
        private readonly ITurnoRepository _turnoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly INotificationService _notificationService;

        public TurnoService(
            ITurnoRepository turnoRepository,
            IUsuarioRepository usuarioRepository,
            INotificationService notificationService)
        {
            _turnoRepository = turnoRepository;
            _usuarioRepository = usuarioRepository;
            _notificationService = notificationService;
        }

        public async Task<Turno> CrearTurnoAsync(CrearTurnoRequest request)
        {
            // Validar y crear turno
            var turno = new Turno
            {
                ClienteId = request.ClienteId,
                BarberoId = request.BarberoId,
                FechaHora = request.FechaHora,
                Estado = "Pendiente",
                DuracionEstimadaEnMinutos = request.DuracionEstimada,
                Orden = await ObtenerProximoOrden(request.BarberoId, request.FechaHora.Date),
                FechaCreacion = DateTime.UtcNow
            };

            await _turnoRepository.AddAsync(turno);

            // Notificar al barbero y cliente
            await _notificationService.EnviarNotificacionTurnoCreado(turno);

            return turno;
        }

        public async Task<Turno> CambiarEstadoTurnoAsync(int turnoId, string estado, int? nuevaPosicion = null)
        {
            var turno = await _turnoRepository.GetByIdAsync(turnoId);
            if (turno == null)
                throw new Exception("Turno no encontrado");

            turno.Estado = estado;

            if (nuevaPosicion.HasValue)
            {
                turno.Orden = nuevaPosicion.Value;
                await ReorganizarTurnosAsync(turno.BarberoId, turno.FechaHora.Date);
            }

            await _turnoRepository.UpdateAsync(turno);
            await _notificationService.EnviarNotificacionCambioTurno(turno);

            return turno;
        }

        public async Task<List<Turno>> ObtenerTurnosPorBarberoAsync(int barberoId, DateTime fecha)
        {
            return await _turnoRepository.GetByBarberoIdAsync(barberoId, fecha);
        }

        public async Task<List<Turno>> ObtenerTurnosPorClienteAsync(int clienteId)
        {
            return await _turnoRepository.GetByClienteIdAsync(clienteId);
        }

        public async Task ReorganizarTurnosAsync(int barberoId, DateTime fecha)
        {
            await _turnoRepository.ReordenarTurnosAsync(barberoId, fecha);
        }

        private async Task<int> ObtenerProximoOrden(int barberoId, DateTime fecha)
        {
            var turnos = await _turnoRepository.GetByBarberoIdAsync(barberoId, fecha);
            if (turnos.Count == 0)
                return 1;

            return turnos.Max(t => t.Orden) + 1;
        }
    }
}
