using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parqueadero.Core.DTOs
{
    public class VehiculoActivoDto
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string TipoVehiculo { get; set; } = string.Empty;
        public DateTime FechaIngreso { get; set; }
        public int MinutosTranscurridos => (int)(DateTime.Now - FechaIngreso).TotalMinutes;
    }
}
