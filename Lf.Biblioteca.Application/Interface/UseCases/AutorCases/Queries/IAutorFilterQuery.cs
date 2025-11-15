using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.AutorContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries
{
    public interface IAutorFilterQuery : IAbstractQuery<string, List<AutorResponse>>
    {
    }
}
