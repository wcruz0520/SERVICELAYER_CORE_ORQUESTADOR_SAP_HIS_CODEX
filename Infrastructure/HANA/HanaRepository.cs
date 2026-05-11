using Application.Interfaces.HANA;
using Domain.Configuration;
using Infrastructure.Helper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using System.Data.Odbc;
using System.Security.Cryptography.Xml;
using System.Text.Json;
using System.Transactions;
using System.Xml.Linq;


namespace Infrastructure.HANA
{
    /// <summary>
    /// Implementación del repositorio de HANA para almacenar y recuperar transferencias de stock
    /// </summary>
    public class HanaRepository : IHanaRepository
    {
        private readonly IHanaConnectionFactory _connectionFactory;
        private readonly OdbcSettings _settings;
        private readonly ILogger<HanaRepository> _logger;

        private readonly ExecuteStoredProcedureHanaAsync _executeStoredProcedureHanaAsync;

        private readonly ResiliencePipeline<bool> _transactionResiliencia;
        //private readonly ResiliencePipeline<IEnumerable<CreateOrderDrivin>> _queryListResiliencia;
        //private readonly ResiliencePipeline<CreateOrderDrivin> _queryResiliencia;



        public HanaRepository(
            IHanaConnectionFactory connectionFactory,
            IOptions<OdbcSettings> settings,
            ILogger<HanaRepository> logger,
            ExecuteStoredProcedureHanaAsync ejecutarSPDinamico)
        {
            _connectionFactory = connectionFactory;
            _settings = settings.Value;
            _logger = logger;
            _executeStoredProcedureHanaAsync = ejecutarSPDinamico;


            // Inicializar pipelines de resiliencia
            _transactionResiliencia = HanaResiliencePipeline.Create<bool>(logger);
            //_queryListResiliencia = HanaResiliencePipeline.Create<IEnumerable<CreateOrderDrivin>>(logger);
            //_queryResiliencia = HanaResiliencePipeline.Create<CreateOrderDrivin>(logger);
           
        }
    }
}




