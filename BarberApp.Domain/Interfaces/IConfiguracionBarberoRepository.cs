using BarberApp.Domain.Entities;
using BarberApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Domain.Interfaces
{
    public interface IConfiguracionBarberoRepository : IRepository<ConfiguracionBarbero>
    {
        Task<ConfiguracionBarbero> GetByBarberoIdAsync(int barberoId);
    }
}