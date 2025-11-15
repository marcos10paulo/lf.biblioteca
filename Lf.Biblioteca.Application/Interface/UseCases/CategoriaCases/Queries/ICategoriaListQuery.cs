using Lf.Biblioteca.Contract.CategoriaContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries
{
    public interface ICategoriaListQuery : IAbstractQuery<List<CategoriaResponse>>
    {
    }
}
