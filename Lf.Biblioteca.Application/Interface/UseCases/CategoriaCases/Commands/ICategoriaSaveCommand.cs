using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.CategoriaContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Commands
{
    public interface ICategoriaSaveCommand : IAbstractCommand<CategoriaRequest, CategoriaResponse>
    {
    }
}
