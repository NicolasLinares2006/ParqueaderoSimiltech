using Parqueadero.Core.DTOs;
using Parqueadero.Core.Interfaces;
using Parqueadero.Infrastructure.Models;
using Parqueadero.Infrastructure.Repositories;

namespace Parqueadero.Core.Services;

public class VehiculoService : IVehiculoService
{
    private readonly IVehiculoRepository _repository;
    private readonly ITarifaService _tarifaService;

    public VehiculoService(IVehiculoRepository repository, ITarifaService tarifaService)
    {
        _repository = repository;
        _tarifaService = tarifaService;
    }

    public async Task<VehiculoActivoDto> RegistrarIngresoAsync(IngresoVehiculoDto ingresoDto)
    {
        // Validar si ya está activo
        var existente = await _repository.GetVehiculoActivoByPlacaAsync(ingresoDto.Placa);
        if (existente != null)
            throw new InvalidOperationException($"El vehículo con placa {ingresoDto.Placa} ya está en el parqueadero");

        var vehiculo = new Vehiculo
        {
            Placa = ingresoDto.Placa.ToUpper(),
            TipoVehiculo = ingresoDto.TipoVehiculo,
            FechaIngreso = DateTime.Now,
            Estado = "Activo",
            CorreoEnviado = false
        };

        var created = await _repository.AddAsync(vehiculo);

        return new VehiculoActivoDto
        {
            Id = created.Id,
            Placa = created.Placa,
            TipoVehiculo = created.TipoVehiculo,
            FechaIngreso = created.FechaIngreso
        };
    }

    public async Task<RespuestaSalidaDto> RegistrarSalidaAsync(string placa)
    {
        var vehiculo = await _repository.GetVehiculoActivoByPlacaAsync(placa);
        if (vehiculo == null)
            throw new KeyNotFoundException($"No se encontró un vehículo activo con placa {placa}");

        // Calcular tiempo
        var fechaSalida = DateTime.Now;
        var tiempoMinutos = (int)(fechaSalida - vehiculo.FechaIngreso).TotalMinutes;
        if (tiempoMinutos < 1) tiempoMinutos = 1; // Mínimo 1 minuto

        // Obtener tarifa
        var tarifa = await _repository.GetTarifaActualAsync(vehiculo.TipoVehiculo);
        var valorPorMinuto = tarifa?.TarifaPorMinuto ?? 50m;
        var valorPagar = tiempoMinutos * valorPorMinuto;

        // Actualizar vehículo
        vehiculo.FechaSalida = fechaSalida;
        vehiculo.TiempoMinutos = tiempoMinutos;
        vehiculo.ValorPagado = valorPagar;
        vehiculo.Estado = "Finalizado";

        await _repository.UpdateAsync(vehiculo);

        return new RespuestaSalidaDto
        {
            Placa = vehiculo.Placa,
            TipoVehiculo = vehiculo.TipoVehiculo,
            TiempoMinutos = tiempoMinutos,
            ValorPagar = valorPagar,
            FechaIngreso = vehiculo.FechaIngreso,
            FechaSalida = fechaSalida
        };
    }

    public async Task<IEnumerable<VehiculoActivoDto>> ObtenerVehiculosActivosAsync()
    {
        var vehiculos = await _repository.GetVehiculosActivosAsync();

        return vehiculos.Select(v => new VehiculoActivoDto
        {
            Id = v.Id,
            Placa = v.Placa,
            TipoVehiculo = v.TipoVehiculo,
            FechaIngreso = v.FechaIngreso
        });
    }
}