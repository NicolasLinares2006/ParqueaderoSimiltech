using Parqueadero.Core.DTOs;

namespace Parqueadero.Core.Interfaces;

public interface IVehiculoService
{
    Task<VehiculoActivoDto> RegistrarIngresoAsync(IngresoVehiculoDto ingresoDto);
    Task<RespuestaSalidaDto> RegistrarSalidaAsync(string placa);
    Task<IEnumerable<VehiculoActivoDto>> ObtenerVehiculosActivosAsync();
}