using Application.Abstractions;
using Application.Commands;
using Application.Interfaces.HANA;
using Domain.Drivin;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace Application.Handlers
{
    public class GetPendingDocumentsCommandHandler 
        : ICommandHandler<GetPendingDocumentsCommand, CreateOrderDrivin>
    {
        private readonly IHanaRepository _hanaRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPendingDocumentsCommandHandler> _logger;

        public GetPendingDocumentsCommandHandler(
            IHanaRepository hanaRepository,
            IMapper mapper,
            ILogger<GetPendingDocumentsCommandHandler> logger)
        {
            _hanaRepository = hanaRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CreateOrderDrivin> HandleAsync(
            GetPendingDocumentsCommand command)
        {
            _logger.LogInformation(
                "Obteniendo documentos pendientes desde HANA");

            // Obtener entidades de dominio desde el Repository
            var entities = await _hanaRepository.GetPendingDocumentDrivinAsync(command.docEntry, command.transaction);

            //var entityList = entities;
            
            //_logger.LogInformation(
            //    $"Se encontraron {entityList.Count} documentos pendientes");

            //// Convertir entidades a DTOs usando Mapster
            //var dtos = _mapper.Map<List<StockTransferSAP>>(entityList);
            
            return entities;
        }
    }
}

