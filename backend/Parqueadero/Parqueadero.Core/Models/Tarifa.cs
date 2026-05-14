using System;
using System.Collections.Generic;

namespace Parqueadero.Infrastructure.Models;

public partial class Tarifa
{
    public int Id { get; set; }

    public string TipoVehiculo { get; set; } = null!;

    public decimal TarifaPorMinuto { get; set; }

    public DateTime FechaVigencia { get; set; }

    public bool? Activo { get; set; }

    public DateTime? CreatedAt { get; set; }
}
