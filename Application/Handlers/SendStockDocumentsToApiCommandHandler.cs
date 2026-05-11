using Application.Abstractions;
using Application.Commands;
using Application.Interfaces.API;
using Domain.Drivin;
using Microsoft.Extensions.Logging;

namespace Application.Handlers
{
    public class SendStockDocumentsToApiCommandHandler 
        : ICommandHandler<SendDocumentsToApiCommand, DrivinApiResponse>
    {
        private readonly IApiClient _apiClient;
        private readonly ILogger<SendStockDocumentsToApiCommandHandler> _logger;

        public SendStockDocumentsToApiCommandHandler(
            IApiClient apiClient,
            ILogger<SendStockDocumentsToApiCommandHandler> logger)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<DrivinApiResponse> HandleAsync(
            SendDocumentsToApiCommand command)
        {
            if (command == null)
            {
                var error = "El comando no puede ser null";
                _logger.LogError(error);
                return new DrivinApiResponse
                {
                    IsSuccess = false,
                    Message = error
                };
            }

            if (command.Document == null)
            {
                var error = "El documento no puede ser null";
                _logger.LogError(error);
                return new DrivinApiResponse
                {
                    IsSuccess = false,
                    Message = error
                };
            }

            try
            {
                var docCode = command.Document.clients.FirstOrDefault()?.orders.FirstOrDefault()?.alt_code ?? "N/A";
                _logger.LogDebug(
                    "Enviando OrdenDrivin DocEntry: {DocEntry} al API", 
                    docCode);

                var result = await _apiClient.SendDocumentAsync(
                    command.Document);

                if (result.IsSuccess)
                {
                    _logger.LogInformation(
                        "OrdenDrivin DocEntry: {DocEntry} enviada exitosamente al API. StatusCode: {StatusCode}",
                        docCode,
                        result.StatusCode);
                }
                else
                {
                    _logger.LogWarning(
                        "Error al enviar OrdenDrivin DocEntry: {DocEntry} al API. StatusCode: {StatusCode}, Error: {Error}", 
                        docCode,
                        result.StatusCode,
                        result.Message);
                }

                return result;
            }
            catch (Exception ex)
            {
                var errorMessage = $"Error inesperado al procesar el comando: {ex.Message}";
                _logger.LogError(ex, errorMessage);
                return new DrivinApiResponse
                {
                    IsSuccess = false,
                    Message = errorMessage
                };
            }
        }


    }
}

