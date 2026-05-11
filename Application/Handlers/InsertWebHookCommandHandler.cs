using Application.Abstractions;
using Application.Commands;
using Application.DTO;
using Application.Interfaces;
using Application.Interfaces.HANA;
using Domain.SAP;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Handlers
{
    public class InsertWebHookCommandHandler 
        : ICommandHandler<InsertWebHookCommand, bool>
    {
        private readonly IHanaRepository _hanaRepository;
       
        private readonly IMapper _mapper;
        private readonly ILogger<InsertWebHookCommandHandler> _logger;

        public InsertWebHookCommandHandler(
            IHanaRepository hanaRepository,
         
            IMapper mapper,
            ILogger<InsertWebHookCommandHandler> logger)
        {
            _hanaRepository = hanaRepository;
        
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<bool> HandleAsync(InsertWebHookCommand command)
        {
            
           
            var inserted = await _hanaRepository.InsertDocumentAsync(command.rawBodyPayLoad);

            

            return inserted;
        }
    }
}

