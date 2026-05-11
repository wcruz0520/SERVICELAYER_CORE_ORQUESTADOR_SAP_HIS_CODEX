using Application.Interfaces;

using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.Services;

public class DrivinApiService : IDrivinApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DrivinApiService> _logger;
    private readonly ISecretProtector _dataProtectionService;

    public DrivinApiService(
        HttpClient httpClient,
        ILogger<DrivinApiService> logger,
        ISecretProtector dataProtectionService)
    {
        _httpClient = httpClient;
        _logger = logger;
        _dataProtectionService = dataProtectionService;
    }

    public async Task<CreateOrderDrivin> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Enviando solicitud de creación de orden a Drivin API");

            var response = await _httpClient.PostAsJsonAsync("orders", request, cancellationToken);
            
            response.EnsureSuccessStatusCode();

            var order = await response.Content.ReadFromJsonAsync<CreateOrderDrivin>(
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true },
                cancellationToken);

            if (order == null)
            {
                throw new InvalidOperationException("La respuesta de la API de Drivin no contiene datos válidos");
            }

            return order;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error HTTP al comunicarse con Drivin API");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado al crear orden en Drivin API");
            throw;
        }
    }
}

