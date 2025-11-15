using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.LivroContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Commands
{
    public interface ILivroSaveCommand : IAbstractCommand<LivroRequest, LivroResponse>
    {
    }
}
