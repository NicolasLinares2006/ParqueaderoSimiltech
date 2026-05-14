using Parqueadero.Core.Interfaces;
using Parqueadero.Infrastructure.Repositories;

namespace Parqueadero.Core.Services;

public class TarifaService : ITarifaService
{
    private readonly IVehiculoRepository _repository;

    public TarifaService(IVehiculoRepository repository)
    {
        _repository = repository;
    }

    public async Task<decimal> CalcularTarifaAsync(string tipoVehiculo, int minutos)
    {
        var tarifa = await _repository.GetTarifaActualAsync(tipoVehiculo);
        var valorPorMinuto = tarifa?.TarifaPorMinuto ?? 50m;
        return minutos * valorPorMinuto;
    }
}