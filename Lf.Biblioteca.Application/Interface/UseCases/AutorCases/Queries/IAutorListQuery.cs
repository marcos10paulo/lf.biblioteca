using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries
{
    public interface IAutorListQuery : IAbstractQuery<List<AutorResponse>>
    {
    }
}
