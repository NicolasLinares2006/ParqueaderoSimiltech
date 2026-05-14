namespace Parqueadero.Core.Interfaces;

public interface IEmailService
{
    Task<bool> EnviarCorreoSalidaAsync(string placa, string tipoVehiculo, int minutos, decimal valor);
}