using Application.Interfaces;
using Application.Services;
using Application.UseCases.API;
using Domain.Drivin;
using Domain.SAP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Text.Json;

namespace SERVICELAYERCORE_ORQUESTADORSAPDRIVIN.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Proteger todos los endpoints con autenticación JWT
public class ExternalApiController : ControllerBase
{
    //private readonly IOrderService _orderService;
    private readonly ILogger<ExternalApiController> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public ExternalApiController(
        //IOrderService orderService,
        ILogger<ExternalApiController> logger,
         IServiceScopeFactory scopeFactory
         )
    {
        //_orderService = orderService;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }



    [HttpPost]

    [Route("/ProcessResponseWebHookDrivin/")]
    public async Task<IActionResult> ProcessResponseWebHookDrivin([FromBody] JsonElement rawBodyPayLoad, CancellationToken cancellationToken)
    {

        try
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();

            _logger.LogInformation($"IP cliente webhook: {clientIp}");


            _logger.LogInformation($"Proceso para guardar Hook empieza | Hook entrante: {rawBodyPayLoad}");


            using var scope = _scopeFactory.CreateScope();
            var useCase = scope.ServiceProvider
                   .GetRequiredService<ProcessWebHookDrivinUseCase>();

            _logger.LogInformation(
                "Ejecutando proceso HANA → DRIVIN");
            var json = rawBodyPayLoad.GetRawText();
            var result = await useCase.ExecuteAsync(json, cancellationToken);


        }

        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error inesperado en ProcessResponseWebHookDrivin");
            return StatusCode(500, new { error = $"Error interno del middleware: {ex.Message}" });
        }

        _logger.LogInformation($"Proceso para guardar el hook termina.");

        return StatusCode(
                   StatusCodes.Status200OK,
                   new
                   {
                       message = "Ok",

                       responseData = "Procesado"
                   });
    }


}

