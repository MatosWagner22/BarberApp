using BarberApp.Domain.Entities;
using BarberApp.Domain.Interfaces;
using BarberApp.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Infrastructure.Repository
{
    public class TurnoRepository : ITurnoRepository
    {
        private readonly ApplicationDbContext _context;

        public TurnoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Turno> GetByIdAsync(int id)
        {
            return await _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Barbero)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Turno>> GetAllAsync()
        {
            return await _context.Turnos
                .Include(t => t.Cliente)
                .Include(t => t.Barbero)
                .ToListAsync();
        }

        public async Task<List<Turno>> GetByBarberoIdAsync(int barberoId, DateTime fecha)
        {
            return await _context.Turnos
                .Include(t => t.Cliente)
                .Where(t => t.BarberoId == barberoId && t.FechaHora.Date == fecha.Date)
                .OrderBy(t => t.Orden)
                .ToListAsync();
        }

        public async Task<List<Turno>> GetByClienteIdAsync(int clienteId)
        {
            return await _context.Turnos
                .Include(t => t.Barbero)
                .Where(t => t.ClienteId == clienteId)
                .OrderBy(t => t.FechaHora)
                .ToListAsync();
        }

        public async Task AddAsync(Turno turno)
        {
            await _context.Turnos.AddAsync(turno);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Turno turno)
        {
            _context.Turnos.Update(turno);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Turno turno)
        {
            _context.Turnos.Remove(turno);
            await _context.SaveChangesAsync();
        }

        public async Task ReordenarTurnosAsync(int barberoId, DateTime fecha)
        {
            var turnos = await GetByBarberoIdAsync(barberoId, fecha);
            int orden = 1;

            foreach (var turno in turnos.OrderBy(t => t.Orden))
            {
                turno.Orden = orden++;
                await UpdateAsync(turno);
            }
        }
    }
}
