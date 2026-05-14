using Microsoft.AspNetCore.Mvc;
using Parqueadero.Core.DTOs;
using Parqueadero.Core.Interfaces;

namespace Parqueadero.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ParqueaderoController : ControllerBase
{
    private readonly IVehiculoService _vehiculoService;
    private readonly IEmailService _emailService;
    private readonly ILogger<ParqueaderoController> _logger;

    public ParqueaderoController(
        IVehiculoService vehiculoService,
        IEmailService emailService,
        ILogger<ParqueaderoController> logger)
    {
        _vehiculoService = vehiculoService;
        _emailService = emailService;
        _logger = logger;
    }

    /// <summary>
    /// Registrar ingreso de un vehículo
    /// </summary>
    [HttpPost("ingreso")]
    public async Task<IActionResult> RegistrarIngreso([FromBody] IngresoVehiculoDto request)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var resultado = await _vehiculoService.RegistrarIngresoAsync(request);
            return Ok(new
            {
                success = true,
                message = "Ingreso registrado exitosamente",
                data = resultado
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar ingreso");
            return StatusCode(500, new { success = false, message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Registrar salida de un vehículo
    /// </summary>
    [HttpPost("salida")]
    public async Task<IActionResult> RegistrarSalida([FromBody] SalidaVehiculoDto request)
    {
        try
        {
            var resultado = await _vehiculoService.RegistrarSalidaAsync(request.Placa);

            // Enviar correo en segundo plano (fire and forget)
            _ = Task.Run(async () =>
            {
                try
                {
                    await _emailService.EnviarCorreoSalidaAsync(
                        resultado.Placa,
                        resultado.TipoVehiculo,
                        resultado.TiempoMinutos,
                        resultado.ValorPagar);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al enviar correo para placa {Placa}", resultado.Placa);
                }
            });

            return Ok(new
            {
                success = true,
                message = "Salida registrada exitosamente",
                data = resultado
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { success = false, message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al registrar salida");
            return StatusCode(500, new { success = false, message = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Obtener vehículos activos en el parqueadero
    /// </summary>
    [HttpGet("activos")]
    public async Task<IActionResult> ObtenerVehiculosActivos()
    {
        try
        {
            var vehiculos = await _vehiculoService.ObtenerVehiculosActivosAsync();
            return Ok(new { success = true, data = vehiculos });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener vehículos activos");
            return StatusCode(500, new { success = false, message = "Error interno del servidor" });
        }
    }
}