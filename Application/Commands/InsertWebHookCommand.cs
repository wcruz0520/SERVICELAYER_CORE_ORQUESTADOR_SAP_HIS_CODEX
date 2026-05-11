using Application.Abstractions;
using Application.DTO;
using Domain.Drivin;
using Domain.SAP;

namespace Application.Commands
{
    public record InsertWebHookCommand(string rawBodyPayLoad) 
        : ICommand<bool>;
}

