using Application.Abstractions;
using Application.Commands;
using Application.DTO;
using Application.Interfaces;
using Domain.Configuration;
using Domain.Drivin;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SAPbobsCOM;
using SAPbouiCOM;
using System.Globalization;
using System.Text.Json;

namespace Application.UseCases.API
{
    /// <summary>
    /// UseCase para obtener transferencias desde SAP (ODBC) e insertarlas en HANA
    /// </summary>
    public class ProcessDocumentsSapUseCase
    {
        private readonly ICommandHandler<GetPendingDocumentsCommand, CreateOrderDrivin> _getDocumentsHandler;
        private readonly ICommandHandler<SendDocumentsToApiCommand, DrivinApiResponse> _sendToApiHandler;

        private readonly ILogger<ProcessDocumentsSapUseCase> _logger;
        private readonly WorkerSettings _settings;

        public ProcessDocumentsSapUseCase(
            ICommandHandler<GetPendingDocumentsCommand, CreateOrderDrivin> getDocumentsHandler,
            ICommandHandler<SendDocumentsToApiCommand, DrivinApiResponse> sendToApiHandler,
            ILogger<ProcessDocumentsSapUseCase> logger,
            IOptions<WorkerSettings> settings)
        {
            _getDocumentsHandler = getDocumentsHandler ?? throw new ArgumentNullException(nameof(getDocumentsHandler));
            _sendToApiHandler = sendToApiHandler ?? throw new ArgumentNullException(nameof(sendToApiHandler));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task<ProcessDocumentsSapUseCaseResult> ExecuteAsync(int DocEntry, int Transaction, CancellationToken cancellationToken = default)
        {
            try
            {
                // Validar parámetros de entrada
                if (DocEntry <= 0)
                {
                    var error = $"DocEntry inválido: {DocEntry}";
                    _logger.LogError(error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }

                if (Transaction <= 0)
                {
                    var error = $"Transaction inválido: {Transaction}";
                    _logger.LogError(error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }

                _logger.LogInformation(
                    "Iniciando obtención de documentos pendientes. DocEntry: {DocEntry}, Transaction: {Transaction}",
                    DocEntry,
                    Transaction);

                CreateOrderDrivin? documentOrderDrivin = null;
                try
                {
                    // 1. Obtener documentos
                    var getCommand = new GetPendingDocumentsCommand(DocEntry, Transaction);
                    documentOrderDrivin = await _getDocumentsHandler.HandleAsync(getCommand);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning(
                        "Operación cancelada al obtener documentos. DocEntry: {DocEntry}, Transaction: {Transaction}",
                        DocEntry,
                        Transaction);
                    throw;
                }
                catch (Exception ex)
                {
                    var error = $"Error al obtener documentos. DocEntry: {DocEntry}, Transaction: {Transaction}. Error: {ex.Message}";
                    _logger.LogError(ex, error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }

                if (documentOrderDrivin == null)
                {
                    var error = $"No se encontró documento para DocEntry: {DocEntry}, Transaction: {Transaction}";
                    _logger.LogWarning(error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }

                var resultValidation = IsJsonDrivinValid(documentOrderDrivin);
                if (resultValidation.IsValid == false)
                {

                    var error = $"Estructura del documento desde HANA no es correcto. DocEntry: {DocEntry} Transaction: {Transaction} | {resultValidation.Message}";
                    _logger.LogWarning(error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }


                // 2. Enviar al API
                DrivinApiResponse sendResult;
                try
                {
                    var sendCommand = new SendDocumentsToApiCommand(documentOrderDrivin);
                    sendResult = await _sendToApiHandler.HandleAsync(sendCommand);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning(
                        "Operación cancelada al enviar documento al API. DocEntry: {DocEntry}, Transaction: {Transaction}",
                        DocEntry,
                        Transaction);
                    throw;
                }
                catch (Exception ex)
                {
                    var error = $"Error inesperado al enviar documento al API. DocEntry: {DocEntry}, Transaction: {Transaction}. Error: {ex.Message}";
                    _logger.LogError(ex, error);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = error
                    };
                }

                if (sendResult.IsSuccess)
                {
                    _logger.LogInformation(
                        "Proceso SAP → DRIVIN completado exitosamente. DocEntry: {DocEntry}, Transaction: {Transaction}, StatusCode: {StatusCode}",
                        DocEntry,
                        Transaction,
                        sendResult.StatusCode);
                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = true,
                        Message = sendResult.Message ?? "Documento enviado exitosamente",
                        ResponseData = sendResult.ResponseData,
                        StatusCode = sendResult.StatusCode
                    };
                }
                else
                {
                    _logger.LogError(
                        "Error en proceso HANA → API. DocEntry: {DocEntry}, Transaction: {Transaction}, StatusCode: {StatusCode}, Error: {Error}",
                        DocEntry,
                        Transaction,
                        sendResult.StatusCode,
                        sendResult.Message);

                    return new ProcessDocumentsSapUseCaseResult
                    {
                        IsSuccess = false,
                        Message = sendResult.Message ?? "Error desconocido al enviar documento",
                        ResponseData = sendResult.ResponseData,
                        StatusCode = sendResult.StatusCode
                    };
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning(
                    "Operación cancelada. DocEntry: {DocEntry}, Transaction: {Transaction}",
                    DocEntry,
                    Transaction);
                throw;
            }
            catch (Exception ex)
            {
                var error = $"Error inesperado al procesar documentos. DocEntry: {DocEntry}, Transaction: {Transaction}. Error: {ex.Message}";
                _logger.LogError(ex, error);
                return new ProcessDocumentsSapUseCaseResult
                {
                    IsSuccess = false,
                    Message = error
                };
            }
        }

        public static (bool IsValid, string Message) IsJsonDrivinValid(CreateOrderDrivin request)
        {
            if (request?.clients == null || !request.clients.Any())
                return (false, "No existen clients en el request.");

            var client = request.clients.First();

            if (string.IsNullOrWhiteSpace(client.code))
                return (false, "El client no tiene código.");

            if (client.time_windows == null || !client.time_windows.Any())
                return (false, "El client no tiene time windows.");

            var timeWindow = client.time_windows.First();

            if (string.IsNullOrWhiteSpace(timeWindow.start))
                return (false, "El time window no tiene fecha de inicio.");

            if (client.orders == null || !client.orders.Any())
                return (false, "El client no tiene orders.");

            var order = client.orders.First();

            if (string.IsNullOrWhiteSpace(order.code))
                return (false, "La order no tiene código.");

            if (order.items == null || !order.items.Any())
                return (false, "La order no tiene items.");

            var item = order.items.First();

            if (string.IsNullOrWhiteSpace(item.code))
                return (false, "El item no tiene código.");

            return (true, "OK");
        }

    }


    public class ProcessDocumentsSapUseCaseResult
    {
        public bool IsSuccess { get; set; }

        public string? Message { get; set; }

        public JsonElement? ResponseData { get; set; }

        public int? StatusCode { get; set; }
    }
}

