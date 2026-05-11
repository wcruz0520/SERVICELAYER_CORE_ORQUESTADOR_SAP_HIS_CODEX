using Application.Abstractions;
using Application.Commands;
using Application.DTO;
using Application.Handlers;
using Application.Interfaces;
using Domain.Configuration;
using Domain.Drivin;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SAPbobsCOM;
using SAPbouiCOM;
using System.Globalization;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Transactions;

namespace Application.UseCases.API
{
    /// <summary>
    /// UseCase para obtener transferencias desde SAP (ODBC) e insertarlas en HANA
    /// </summary>
    public class ProcessWebHookDrivinUseCase
    {
        private readonly ICommandHandler<InsertWebHookCommand, bool> _insertWebHookdHandler;
        
        private readonly ILogger<ProcessWebHookDrivinUseCase> _logger;
        private readonly WorkerSettings _settings;

        public ProcessWebHookDrivinUseCase(
            ICommandHandler<InsertWebHookCommand, bool> insertWebHookdHandler,
            
            ILogger<ProcessWebHookDrivinUseCase> logger,
            IOptions<WorkerSettings> settings)
        {
            _insertWebHookdHandler = insertWebHookdHandler ?? throw new ArgumentNullException(nameof(insertWebHookdHandler));
            
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _settings = settings?.Value ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task<ProcessWebHookDrivinUseCaseResult> ExecuteAsync(string rawBodyPayLoad, CancellationToken cancellationToken = default)
        {
            try
            {
                // Insertar inmediatamente el raw pyload del webhook
                var insertCommand = new InsertWebHookCommand(rawBodyPayLoad);
                var inserted = await _insertWebHookdHandler.HandleAsync(insertCommand);

               

                return new ProcessWebHookDrivinUseCaseResult
                {
                    IsSuccess = false,
                    Message = ""
                };
            

            }
            catch (Exception ex)
            {
                var error = $"Error al obtener documentos. Error: {ex.Message}";
                _logger.LogError(ex, error);
                return new ProcessWebHookDrivinUseCaseResult
                {
                    IsSuccess = false,
                    Message = error
                };
            }
        }

        public static bool IsJsonDrivinValid(ResponseWebHookEntity request)
        {

            return true;
        }
    }


    public class ProcessWebHookDrivinUseCaseResult
    {
        public bool IsSuccess { get; set; }
        
        public string? Message { get; set; }

        public int DocumentsInserted { get; set; }

        public int? StatusCode { get; set; }
    }
}

