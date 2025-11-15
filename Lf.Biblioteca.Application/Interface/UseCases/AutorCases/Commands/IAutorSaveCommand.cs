using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.AutorContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Commands
{
    public interface IAutorSaveCommand : IAbstractCommand<AutorRequest, AutorResponse>
    {
    }
}
