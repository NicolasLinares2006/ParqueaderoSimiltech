using Microsoft.EntityFrameworkCore;
using Parqueadero.Infrastructure.Data;
using Parqueadero.Infrastructure.Models;

namespace Parqueadero.Infrastructure.Repositories;

public class VehiculoRepository : IVehiculoRepository
{
    private readonly ParqueaderoContext _context;

    public VehiculoRepository(ParqueaderoContext context)
    {
        _context = context;
    }

    public async Task<Vehiculo?> GetVehiculoActivoByPlacaAsync(string placa)
    {
        return await _context.Vehiculos
            .FirstOrDefaultAsync(v => v.Placa == placa && v.Estado == "Activo");
    }

    public async Task<Vehiculo> AddAsync(Vehiculo vehiculo)
    {
        vehiculo.CreatedAt = DateTime.Now;
        vehiculo.Estado = "Activo";
        await _context.Vehiculos.AddAsync(vehiculo);
        await _context.SaveChangesAsync();
        return vehiculo;
    }

    public async Task UpdateAsync(Vehiculo vehiculo)
    {
        vehiculo.UpdatedAt = DateTime.Now;
        _context.Vehiculos.Update(vehiculo);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Vehiculo>> GetVehiculosActivosAsync()
    {
        return await _context.Vehiculos
            .Where(v => v.Estado == "Activo")
            .OrderByDescending(v => v.FechaIngreso)
            .ToListAsync();
    }

    public async Task<Tarifa?> GetTarifaActualAsync(string tipoVehiculo)
    {
        return await _context.Tarifas
            .Where(t => t.TipoVehiculo == tipoVehiculo &&
                        t.Activo == true &&
                        t.FechaVigencia <= DateTime.Now)
            .OrderByDescending(t => t.FechaVigencia)
            .FirstOrDefaultAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}