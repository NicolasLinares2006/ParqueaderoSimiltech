using Parqueadero.Infrastructure.Models;

namespace Parqueadero.Infrastructure.Repositories;

public interface IVehiculoRepository
{
    Task<Vehiculo?> GetVehiculoActivoByPlacaAsync(string placa);
    Task<Vehiculo> AddAsync(Vehiculo vehiculo);
    Task UpdateAsync(Vehiculo vehiculo);
    Task<IEnumerable<Vehiculo>> GetVehiculosActivosAsync();
    Task<Tarifa?> GetTarifaActualAsync(string tipoVehiculo);
    Task SaveChangesAsync();
}