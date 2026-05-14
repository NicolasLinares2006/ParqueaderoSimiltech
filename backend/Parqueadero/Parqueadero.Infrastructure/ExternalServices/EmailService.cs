using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Parqueadero.Core.Interfaces;
using Parqueadero.Infrastructure.Data;
using Parqueadero.Infrastructure.Models;

namespace Parqueadero.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiBaseUrl;
    private readonly string _usuario;
    private readonly string _password;
    private readonly string _destinatario;
    private readonly string _origen;
    private readonly ParqueaderoContext _context;

    public EmailService(HttpClient httpClient, IConfiguration config, ParqueaderoContext context)
    {
        _httpClient = httpClient;
        _context = context;
        _apiBaseUrl = config["EmailApi:BaseUrl"] ?? "";
        _usuario = config["EmailApi:User"] ?? "";
        _password = config["EmailApi:Password"] ?? "";
        _destinatario = config["EmailApi:Destinatario"] ?? "";
        _origen = config["EmailApi:Origen"] ?? "";
    }

    public async Task<bool> EnviarCorreoSalidaAsync(string placa, string tipoVehiculo, int minutos, decimal valor)
    {
        var log = new LogsCorreo
        {
            Destinatario = _destinatario,
            Asunto = $"Salida de vehículo - Placa {placa}",
            Cuerpo = GenerarCuerpoHtml(placa, tipoVehiculo, minutos, valor),
            FechaEnvio = DateTime.Now
        };

        try
        {
            // 1. Obtener token JWT
            var token = await ObtenerTokenAsync();
            if (string.IsNullOrEmpty(token))
            {
                log.Estado = "Fallido";
                log.ErrorMensaje = "No se pudo obtener el token de autenticación";
                await GuardarLog(log);
                return false;
            }

            // 2. Configurar el token en el header
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            // 3. Construir el request según la documentación
            var emailRequest = new
            {
                configParams = new
                {
                    idUser = "parqueadero_app",
                    idMessage = $"salida_{placa}_{DateTime.Now.Ticks}"
                },
                receivers = new
                {
                    emailOrigen = _origen,
                    to = new[] { _destinatario },
                    copyTo = new string[] { },
                    hiddenCopyTo = new string[] { }
                },
                email = new
                {
                    subject = log.Asunto,
                    urlHeader = "",
                    urlFooter = "",
                    message = log.Cuerpo,
                    url_files = new string[] { }
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(emailRequest),
                Encoding.UTF8,
                "application/json");

            // 4. Enviar correo
            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/email/sendEmail", content);

            log.Estado = response.IsSuccessStatusCode ? "Exitoso" : "Fallido";
            if (!response.IsSuccessStatusCode)
                log.ErrorMensaje = await response.Content.ReadAsStringAsync();

            await GuardarLog(log);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            log.Estado = "Fallido";
            log.ErrorMensaje = ex.Message;
            await GuardarLog(log);
            return false;
        }
    }

    private async Task<string?> ObtenerTokenAsync()
    {
        try
        {
            var loginRequest = new
            {
                username = _usuario,
                password = _password
            };

            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/api/token", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

            return tokenResponse?.token;
        }
        catch
        {
            return null;
        }
    }

    private string GenerarCuerpoHtml(string placa, string tipoVehiculo, int minutos, decimal valor)
    {
        return $@"
            <h2>Salida Registrada</h2>
            <p><strong>Placa:</strong> {placa}</p>
            <p><strong>Tipo:</strong> {tipoVehiculo}</p>
            <p><strong>Tiempo:</strong> {minutos} minutos</p>
            <p><strong>Valor:</strong> ${valor:N2}</p>
            <p><strong>Fecha:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>";
    }

    private async Task GuardarLog(LogsCorreo log)
    {
        await _context.LogsCorreos.AddAsync(log);
        await _context.SaveChangesAsync();
    }
}

// Clase para deserializar la respuesta del token
public class TokenResponse
{
    public int code { get; set; }
    public string message { get; set; } = string.Empty;
    public string token { get; set; } = string.Empty;
}