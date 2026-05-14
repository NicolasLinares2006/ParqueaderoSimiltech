using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parqueadero.Core.DTOs
{
    public class IngresoVehiculoDto
    {
        public string Placa { get; set; } = string.Empty;
        public string TipoVehiculo { get; set; } = string.Empty; // "Carro" o "Moto"
    }
}