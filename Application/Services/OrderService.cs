using Application.Interfaces;
using Domain.Drivin;
using Domain.SAP;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class OrderService : IOrderService
{
    private readonly IDrivinApiService _drivinApiService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IDrivinApiService drivinApiService,
        ILogger<OrderService> logger)
    {
        _drivinApiService = drivinApiService;
        _logger = logger;
    }

    public async Task<CreateOrderDrivin> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creando orden en Drivin para el cliente: {CustomerId}", request.CustomerId);
        
        try
        {
            var order = await _drivinApiService.CreateOrderAsync(request, cancellationToken);
            _logger.LogInformation("Orden creada exitosamente con ID: {OrderId}", order.clients.First().orders.First().alt_code);
            return order;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear orden en Drivin");
            throw;
        }
    }

    public Task<CreateOrderDrivin> CreateOrderAsync(SapDrivinTableDTO SapDrivinTableDTO, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}

public interface IOrderService
{
    Task<CreateOrderDrivin> CreateOrderAsync(SapDrivinTableDTO SapDrivinTableDTO, CancellationToken cancellationToken = default);
}

