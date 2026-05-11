//using Domain.Drivin;
using System.Threading.Tasks;

namespace Application.Interfaces.API
{
    /// <summary>
    /// Interfaz para cliente de API externa
    /// </summary>
    public interface IApiClient
    {
        /// <summary>
        /// Envía un documento a la API externa
        /// </summary>
        //Task<DrivinApiResponse> SendDocumentAsync(
        //    CreateOrderDrivin Document, 
        //    CancellationToken cancellationToken = default);

        /// <summary>
        /// Envía múltiples transferencias a la API externa
        ///// </summary>
        //Task<(int SuccessCount, int FailureCount, List<string> Errors)> SendStockTransfersAsync(
        //    IEnumerable<CreateOrderDrivin> transfers, 
        //    CancellationToken cancellationToken = default);
    }
}





