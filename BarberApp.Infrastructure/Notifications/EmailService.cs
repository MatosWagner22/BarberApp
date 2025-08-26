using BarberApp.Domain.Entities;
using BarberApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Infrastructure.Notifications
{
    public class EmailService : INotificationService
    {
        public async Task EnviarNotificacionTurnoCreado(Turno turno)
        {
            // Implementar lógica de envío de email
            await Task.CompletedTask;
        }

        public async Task EnviarNotificacionCambioTurno(Turno turno)
        {
            // Implementar lógica de envío de email
            await Task.CompletedTask;
        }
    }
}
