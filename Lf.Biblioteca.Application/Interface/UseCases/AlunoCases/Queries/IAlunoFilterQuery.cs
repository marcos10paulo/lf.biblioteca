using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.AlunoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries
{
    public interface IAlunoFilterQuery : IAbstractQuery<string, List<AlunoResponse>>
    {
    }
}
