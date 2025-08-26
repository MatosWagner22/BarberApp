using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberApp.Application.DTOs
{
    public class CambiarEstadoTurnoDto
    {
        public string Estado { get; set; }
        public int? NuevaPosicion { get; set; }
    }
}
