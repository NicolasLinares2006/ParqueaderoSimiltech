using System;
using System.Collections.Generic;

namespace Parqueadero.Infrastructure.Models;

public partial class LogsCorreo
{
    public int Id { get; set; }

    public int VehiculoId { get; set; }

    public string? Destinatario { get; set; }

    public string? Asunto { get; set; }

    public string? Cuerpo { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime? FechaEnvio { get; set; }

    public string? ErrorMensaje { get; set; }

    public virtual Vehiculo Vehiculo { get; set; } = null!;
}
