using Application.Abstractions;
using Application.DTO;
using Domain.Drivin;
using System;
using System.Collections.Generic;

namespace Application.Commands
{
    public record GetPendingDocumentsCommand(int docEntry, int transaction) 
        : ICommand<CreateOrderDrivin>;
}

