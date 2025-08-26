using BarberApp.Domain.Entities;
using BarberApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Domain.Interfaces
{
    public interface ITurnoRepository : IRepository<Turno>
    {
        Task<List<Turno>> GetByBarberoIdAsync(int barberoId, DateTime fecha);
        Task<List<Turno>> GetByClienteIdAsync(int clienteId);
        Task ReordenarTurnosAsync(int barberoId, DateTime fecha);
    }
}