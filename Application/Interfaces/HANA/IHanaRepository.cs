//using Application.Commands;
//using Domain.Drivin;
//using Domain.SAP;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Interfaces.HANA
{
    /// <summary>
    /// Interfaz para repositorio de acceso a HANA mediante ODBC
    /// </summary>
    public interface IHanaRepository
    {



        /// <summary>
        /// Inserta transferencias de stock en la tabla histórica de HANA
        /// </summary>
        //Task<bool> InsertDocumentAsync(
        //    string rawBodyPayLoad,
        //    //OdbcConnection connection,
        //    //OdbcTransaction transaction,
        //    CancellationToken cancellationToken = default);

        ///// <summary>
        ///// Marca una transferencia como procesada
        ///// </summary>
        ///// 
        ////Task<CreateOrderDrivin> GetPendingDocumentDrivinAsync(
        ////    int docEntry,
        ////    int transaction,
        ////    CancellationToken cancellationToken = default);

     

        ///// <summary>
        ///// Verifica si una transferencia ya existe en HANA
        ///// </summary>
        //Task<bool> ExistsAsync(
        //    int docEntry, 
        //    CancellationToken cancellationToken = default);

       
    }
}

