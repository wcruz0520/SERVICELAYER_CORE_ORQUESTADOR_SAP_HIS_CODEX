using Application.Interfaces.API;
using Domain.Configuration;
//using Domain.Drivin;
//using Domain.SAP;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Infrastructure.API
{
    /// <summary>
    /// Implementación del cliente de API externa para enviar documentos SAP a Drivin
    /// </summary>
    public class ApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiClient> _logger;
        private readonly OptionSecretsSL _secrets;
        private readonly JsonSerializerOptions _jsonOptions;
        private const int DefaultTimeoutSeconds = 30;
        private readonly IConfiguration _configuration;

        public ApiClient(
            HttpClient httpClient,
            ILogger<ApiClient> logger,
            IOptions<OptionSecretsSL> secrets,
            IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _secrets = secrets?.Value ?? throw new ArgumentNullException(nameof(secrets));
            _configuration = configuration;
            // Configurar JsonSerializerOptions una sola vez
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };

            // Validar y configurar BaseAddress
            if (string.IsNullOrWhiteSpace(_secrets.ApiBaseURL))
            {
                throw new InvalidOperationException(
                    "ApiBaseURL no está configurada en OptionSecretsSL");
            }

            var baseUrl = _secrets.ApiBaseURL;
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
            {
                throw new InvalidOperationException(
                    $"ApiBaseURL no es una URL válida: {_secrets.ApiBaseURL}");
            }

            _httpClient.BaseAddress = baseUri;
            
            // NO establecer Content-Type aquí - PostAsJsonAsync lo hace automáticamente
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Add("x-api-key", _secrets.ApiKey);
            
            // Configurar timeout
            _httpClient.Timeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);

            _logger.LogInformation(
                $"ApiClient inicializado con BaseAddress: {baseUri}");
        }

        /// <summary>
        /// Envía un documento SAP a la API externa
        /// </summary>
        //public async Task<DrivinApiResponse> SendDocumentAsync(
        //    CreateOrderDrivin document,
        //    CancellationToken cancellationToken = default)
        //{
        //    // Validar entrada
        //    if (document == null)
        //    {
        //        const string error = "El documento no puede ser null";
        //        _logger.LogWarning(error);
        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = false,
        //            Message = error
        //        };
        //    }

        //    // Validar endpoint
        //    if (string.IsNullOrWhiteSpace(_secrets.EndPointCreateOrder))
        //    {
        //        const string error = "GetSapDrivinTableEndPoint no está configurado";
        //        _logger.LogError(error);
        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = false,
        //            Message = error
        //        };
        //    }

        //    var secretsSection = _configuration.GetSection("ExternalServices:OptionSecretsSL:Drivin");
        //    var bodega = "";

        //    switch (document.clients.First().orders.First().custom_1)
        //    {
        //       case "MATR":
        //            bodega = secretsSection["MATR"];
        //            break;
        //        case "HERR":
        //            bodega = secretsSection["HERR"];
        //            break;
        //        case "INMA":
        //            bodega = secretsSection["INMA"];
        //            break;
        //        default:
        //            bodega = secretsSection["MATR"];
        //            _logger.LogWarning(
        //                $"Bodega desconocida para custom_1.Usando endpoint por defecto {secretsSection["MATR"]}",
        //                document.clients.First().orders.First().custom_1);
        //            break;
        //    }

            

        //    var endpoint = _secrets.EndPointCreateOrder + bodega;
        //    _logger.LogInformation("BaseUrl: {BaseUrl}", $"{_httpClient.BaseAddress + endpoint}");

        //    try
        //    {
        //        var docCode = document.clients.First().orders.First().code ?? "N/A";
        //        _logger.LogInformation(
        //            "Enviando documento Code={Code} al endpoint {Endpoint}",
        //            docCode,
        //            endpoint);
        //        var json = JsonSerializer.Serialize(document, _jsonOptions);
        //        using var response = await _httpClient.PostAsJsonAsync(
        //            endpoint,
        //            document,
        //            cancellationToken);

        //        return await ProcessResponseAsync(response, cancellationToken);
        //    }
        //    catch (ArgumentNullException ex)
        //    {
        //        var errorMessage = $"Argumento inválido: {ex.Message}";
        //        _logger.LogError(ex, errorMessage);
        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = false,
        //            Message = errorMessage
        //        };
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        var errorMessage = $"Operación inválida: {ex.Message}";
        //        _logger.LogError(ex, errorMessage);
        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = false,
        //            Message = errorMessage
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        // Excepciones no transitorias (ya manejadas) o errores inesperados
        //        // Las excepciones transitorias (HttpRequestException, TaskCanceledException) 
        //        // se propagan para que Polly las maneje con retry
        //        var errorMessage = $"Error inesperado: {ex.Message}";
        //        _logger.LogError(
        //            ex,
        //            "{ErrorMessage} al enviar documento",
        //            errorMessage);
        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = false,
        //            Message = errorMessage
        //        };
        //    }
        //}

        ///// <summary>
        ///// Procesa la respuesta HTTP y determina si fue exitosa
        ///// </summary>
        //private async Task<DrivinApiResponse> ProcessResponseAsync(
        //    HttpResponseMessage response,
        //    CancellationToken cancellationToken)
        //{
        //    var statusCode = (int)response.StatusCode;
        //    var content = await response.Content.ReadAsStringAsync(cancellationToken);

        //    JsonElement? responseData = null;
        //    try
        //    {
        //        if (!string.IsNullOrWhiteSpace(content))
        //        {
        //            using var doc = JsonDocument.Parse(content);
        //            responseData = doc.RootElement.Clone();
        //        }
        //    }
        //    catch (JsonException ex)
        //    {
        //        _logger.LogWarning(ex, "No se pudo parsear la respuesta como JSON: {Content}", content);
        //    }

        //    if (response.IsSuccessStatusCode)
        //    {
        //        _logger.LogInformation(
        //            "Documento enviado exitosamente. StatusCode={StatusCode}, Response={Response}",
        //            statusCode,
        //            content);

        //        return new DrivinApiResponse
        //        {
        //            IsSuccess = true,
        //            Message = "Documento enviado exitosamente",
        //            ResponseData = responseData,
        //            StatusCode = statusCode
        //        };
        //    }

        //    // Manejo específico por código HTTP
        //    var errorMessage = response.StatusCode switch
        //    {
        //        HttpStatusCode.BadRequest => 
        //            $"Solicitud inválida (400): {ExtractErrorMessage(content)}",
                
        //        HttpStatusCode.Unauthorized => 
        //            "No autorizado (401). Verificar credenciales de la API",
                
        //        HttpStatusCode.Forbidden => 
        //            "Acceso prohibido (403). Verificar permisos",
                
        //        HttpStatusCode.NotFound => 
        //            $"Endpoint no encontrado (404): {_secrets.EndPointCreateOrder}",
                
        //        HttpStatusCode.Conflict => 
        //            $"Conflicto (409): El documento ya existe. {ExtractErrorMessage(content)}",
                
        //        HttpStatusCode.UnprocessableEntity => 
        //            $"Entidad no procesable (422): {ExtractErrorMessage(content)}",
                
        //        HttpStatusCode.TooManyRequests => 
        //            "Demasiadas solicitudes (429). El API está limitando la velocidad",
                
        //        HttpStatusCode.InternalServerError => 
        //            FormatInternalServerError(content),
                
        //        HttpStatusCode.BadGateway => 
        //            "Bad Gateway (502). El servidor API no está disponible",
                
        //        HttpStatusCode.ServiceUnavailable => 
        //            "Servicio no disponible (503). El API está temporalmente fuera de servicio",
                
        //        _ => $"Error HTTP {statusCode}: {ExtractErrorMessage(content)}"
        //    };

        //    _logger.LogWarning(
        //        "Error al enviar documento al endpoint {Endpoint}. StatusCode={StatusCode}, Error={ErrorMessage}",
        //        _secrets.EndPointCreateOrder,
        //        statusCode,
        //        errorMessage);

        //    return new DrivinApiResponse
        //    {
        //        IsSuccess = false,
        //        Message = errorMessage,
        //        ResponseData = responseData,
        //        StatusCode = statusCode
        //    };
        //}

        /// <summary>
        /// Formatea el mensaje de error 500 de manera más clara
        /// </summary>
        private string FormatInternalServerError(string content)
        {
            var errorMessage = ExtractErrorMessage(content);
            
            // Detectar errores comunes de configuración del servidor
            if (errorMessage.Contains("Unable to resolve service", StringComparison.OrdinalIgnoreCase) ||
                errorMessage.Contains("InvalidOperationException", StringComparison.OrdinalIgnoreCase))
            {
                return $"Error de configuración del servidor API (500): " +
                       $"El servidor no puede resolver sus dependencias. " +
                       $"Verificar la configuración de Dependency Injection en el servidor. " +
                       $"Detalle: {errorMessage}";
            }

            return $"Error interno del servidor (500): {errorMessage}";
        }

       

        private string ExtractErrorMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);

                // Caso: { "status": "error", "response": { "description": "Invalid API key" } }
                if (doc.RootElement.TryGetProperty("response", out var response) &&
                    response.TryGetProperty("description", out var desc))
                {
                    return desc.GetString() ?? json;
                }

                // Caso: errors por campo
                if (response.TryGetProperty("details", out var details))
                {
                    var errors = new List<string>();

                    foreach (var item in details.EnumerateArray())
                    {
                        foreach (var field in item.EnumerateObject())
                        {
                            foreach (var msg in field.Value.EnumerateArray())
                            {
                                errors.Add($"{field.Name}: {msg.GetString()}");
                            }
                        }
                    }

                    return string.Join(" | ", errors);
                }

                // Caso: 500 → { "status": "500", "error": "Internal Server Error" }
                if (doc.RootElement.TryGetProperty("error", out var error))
                {
                    return error.GetString() ?? json;
                }
            }
            catch
            {
                // No era JSON válido
            }

            return json;
        }


        /// <summary>
        /// Envía múltiples documentos a la API externa
        /// </summary>
        //public async Task<(int SuccessCount, int FailureCount, List<string> Errors)> SendStockTransfersAsync(
        //    IEnumerable<CreateOrderDrivin> documents,
        //    CancellationToken cancellationToken = default)
        //{
        //    if (documents == null)
        //    {
        //        _logger.LogWarning("La lista de documentos es null");
        //        return (0, 0, new List<string> { "La lista de documentos es null" });
        //    }

        //    var documentList = documents.ToList();
            
        //    if (!documentList.Any())
        //    {
        //        _logger.LogInformation("No hay documentos para enviar");
        //        return (0, 0, new List<string>());
        //    }

        //    _logger.LogInformation(
        //        "Iniciando envío de {Count} documentos a la API externa",
        //        documentList.Count);

        //    var successCount = 0;
        //    var failureCount = 0;
        //    var errors = new List<string>();

        //    foreach (var document in documentList)
        //    {
        //        // Si se canceló, no continuar
        //        cancellationToken.ThrowIfCancellationRequested();

        //        var result = await SendDocumentAsync(document, cancellationToken);

        //        if (result.IsSuccess)
        //        {
        //            successCount++;
        //        }
        //        else
        //        {
        //            failureCount++;
        //            errors.Add($"DocEntry {document.clients.First().orders.FirstOrDefault().code}: {result.Message ?? "Error desconocido"}");
        //        }

        //        // Pausa entre requests para no sobrecargar la API
        //        // Solo si no es el último elemento
        //        if (document != documentList.Last())
        //        {
        //            await Task.Delay(100, cancellationToken);
        //        }
        //    }

        //    _logger.LogInformation(
        //        "Envío completado: {SuccessCount} exitosas, {FailureCount} fallidas de {TotalCount} documentos",
        //        successCount,
        //        failureCount,
        //        documentList.Count);

        //    return (successCount, failureCount, errors);
        //}

      
    }
}

