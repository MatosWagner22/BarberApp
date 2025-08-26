using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Domain.Entities
{
    public class Turno
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public virtual Usuario Cliente { get; set; }
        public int BarberoId { get; set; }
        public virtual Usuario Barbero { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; }
        public int DuracionEstimadaEnMinutos { get; set; }
        public int Orden { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
