using System;
using System.Collections.Generic;

namespace Parqueadero.Infrastructure.Models;

public partial class Vehiculo
{
    public int Id { get; set; }

    public string Placa { get; set; } = null!;

    public string TipoVehiculo { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public DateTime? FechaSalida { get; set; }

    public int? TiempoMinutos { get; set; }

    public decimal? ValorPagado { get; set; }

    public bool? CorreoEnviado { get; set; }

    public string? Estado { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<LogsCorreo> LogsCorreos { get; set; } = new List<LogsCorreo>();
}
