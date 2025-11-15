using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.EmprestimoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands
{
    public interface IEmprestimoSaveCommand : IAbstractCommand<EmprestimoRequest, EmprestimoResponse>
    {
    }
}
