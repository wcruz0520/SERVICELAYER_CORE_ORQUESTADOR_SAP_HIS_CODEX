using Application.Abstractions;
using Domain.Drivin;

namespace Application.Commands
{
    public record SendDocumentsToApiCommand(CreateOrderDrivin Document) 
        : ICommand<DrivinApiResponse>;
}

