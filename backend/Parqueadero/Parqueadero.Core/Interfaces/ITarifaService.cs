namespace Parqueadero.Core.Interfaces;

public interface ITarifaService
{
    Task<decimal> CalcularTarifaAsync(string tipoVehiculo, int minutos);
}