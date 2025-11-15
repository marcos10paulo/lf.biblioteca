using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.AlunoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Commands
{
    public interface IAlunoSaveCommand : IAbstractCommand<AlunoRequest, AlunoResponse>
    {
    }
}
