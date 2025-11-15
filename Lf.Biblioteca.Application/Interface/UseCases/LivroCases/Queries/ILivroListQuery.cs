using Lf.Biblioteca.Contract.LivroContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries
{
    public interface ILivroListQuery : IAbstractQuery<List<LivroResponse>>
    {
    }
}
