using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.RenovacaoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands
{
    public interface IRenovarCommand : IAbstractCommand<RenovacaoRequest, bool>
    {
    }
}
