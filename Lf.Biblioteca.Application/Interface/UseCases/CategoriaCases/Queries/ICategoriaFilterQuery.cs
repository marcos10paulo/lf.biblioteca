using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.CategoriaContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries
{
    public interface ICategoriaFilterQuery : IAbstractQuery<string, List<CategoriaResponse>>
    {
    }
}
