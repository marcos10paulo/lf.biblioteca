using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.LivroContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries
{
    public interface ILivroGetQuery :IAbstractQuery<int, LivroResponse>
    {
    }
}
