using Application.Interfaces;
using Application.Services;
using Application.UseCases.API;
using Domain.SAP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace SERVICELAYERCORE_ORQUESTADORSAPDRIVIN.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Proteger todos los endpoints con autenticación JWT
public class OrdersController : ControllerBase
{
    //private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public OrdersController(
        //IOrderService orderService,
        ILogger<OrdersController> logger,
         IServiceScopeFactory scopeFactory
         )
    {
        //_orderService = orderService;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider
                   .GetRequiredService<ProcessDocumentsSapUseCase>();

            //_logger.LogInformation("Ejecutando proceso HANA → API");

            //var result = await useCase.ExecuteAsync(cancellationToken);

            //var order = await _orderService.CreateOrderAsync(request, cancellationToken);
            //return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden");
            return StatusCode(500, new { error = "Error interno del servidor al crear la orden" });
        }
    }

    [HttpPost]
    [Route("/ProcesarDocumento/")]
    public async Task<IActionResult> ProcesarDocumento(SapDrivinTable sapDrivinTable, CancellationToken cancellationToken)
    {
        var docEntry = 0;
        var transaction = 0;

        try
        {
            // Validar ModelState
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("ModelState inválido en ProcesarDocumento");
                return BadRequest(ModelState);
            }

            // Validar que sapDrivinTable no sea null
            if (sapDrivinTable == null)
            {
                _logger.LogError("sapDrivinTable es null en ProcesarDocumento");
                return BadRequest(new { error = "sapDrivinTable no puede ser null" });
            }

            docEntry = sapDrivinTable.SapDocEntry;
            transaction = sapDrivinTable.Transaction;

            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider
                   .GetRequiredService<ProcessDocumentsSapUseCase>();

            _logger.LogInformation(
                "Ejecutando proceso HANA → DRIVIN. DocEntry: {DocEntry}, Transaction: {Transaction}",
                docEntry,
                transaction);

            var result = await useCase.ExecuteAsync(docEntry, transaction, cancellationToken);

            // Procesar ResponseData
            var jsonString = string.Empty;
            if (result.ResponseData.HasValue)
            {
                jsonString = result.ResponseData.Value.GetRawText();
            }

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Proceso completado exitosamente. DocEntry: {DocEntry}, Transaction: {Transaction}, StatusCode: {StatusCode}",
                    docEntry,
                    transaction,
                    result.StatusCode);

                return StatusCode(
                    StatusCodes.Status200OK,
                    new
                    {
                        message = result.Message,
                        ////jsonString = jsonString,
                        //docEntry = docEntry,
                        //transaction = transaction,
                        responseData = result.ResponseData.HasValue ? result.ResponseData.Value : (object?)null
                    });
            }
            else
            {
                // Establecer código de estado HTTP basado en result.StatusCode o default a 500
                var statusCode = result.StatusCode ?? 500;
                _logger.LogError(
                    "Error en proceso HANA → DRIVIN. DocEntry: {DocEntry}, Transaction: {Transaction}, StatusCode: {StatusCode}, Message: {Message}",
                    docEntry,
                    transaction,
                    statusCode,
                    result.Message);

                return StatusCode(
                    statusCode,
                    new
                    {
                        error = result.Message,
                        //jsonString = jsonString,
                        docEntry = docEntry,
                        transaction = transaction,
                        responseData = result.ResponseData.HasValue ? result.ResponseData.Value : (object?)null
                    });
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning(
                "Operación cancelada. DocEntry: {DocEntry}, Transaction: {Transaction}",
                docEntry,
                transaction);
            return StatusCode(499, new { error = "Operación cancelada", docEntry, transaction });
        }
        catch (ArgumentNullException ex)
        {
            _logger.LogError(
                ex,
                "Argumento null. DocEntry: {DocEntry}, Transaction: {Transaction}",
                docEntry,
                transaction);
            return BadRequest(new { error = $"Argumento inválido: {ex.Message}", docEntry, transaction });
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(
                ex,
                "Operación inválida. DocEntry: {DocEntry}, Transaction: {Transaction}",
                docEntry,
                transaction);
            return StatusCode(500, new { error = $"Operación inválida: {ex.Message}", docEntry, transaction });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado en ProcesarDocumento. DocEntry: {DocEntry}, Transaction: {Transaction}",
                docEntry,
                transaction);
            return StatusCode(500, new { error = $"Error interno del servidor: {ex.Message}", docEntry, transaction });
        }
    }

    [HttpPost]
    [Route("/UpdateSapDrivinTable/")]
    public async Task<IActionResult> UpdateSapDrivinTable(SapDrivinTable sapDrivinTable, CancellationToken cancellationToken)
    {
        try
        {

            
            throw new NotImplementedException();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden");
            return StatusCode(500, new { error = "Error interno del servidor al crear la orden" });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrder(string id)
    {
        // Implementar según necesidad
        return Ok(new { message = "Endpoint pendiente de implementación", orderId = id });
    }
}

