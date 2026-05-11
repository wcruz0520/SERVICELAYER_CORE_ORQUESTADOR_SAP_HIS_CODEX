using Domain.Drivin;

namespace Application.Interfaces;

public interface IDrivinApiService
{
    Task<CreateOrderDrivin> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
}

public class CreateOrderRequest
{
    public string? CustomerId { get; set; }
    public List<OrderItemRequest>? Items { get; set; }
}

public class OrderItemRequest
{
    public string? ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

