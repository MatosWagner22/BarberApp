using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Application.DTOs
{
    public class CrearTurnoRequest
    {
        public int ClienteId { get; set; }
        public int BarberoId { get; set; }
        public DateTime FechaHora { get; set; }
        public int DuracionEstimada { get; set; }
    }
}
