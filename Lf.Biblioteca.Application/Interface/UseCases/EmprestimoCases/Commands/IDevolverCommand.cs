using Lf.Biblioteca.Contract.DevolverContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands
{
    public interface IDevolverCommand : IAbstractCommand<DevolverRequest, bool>
    {
    }
}
