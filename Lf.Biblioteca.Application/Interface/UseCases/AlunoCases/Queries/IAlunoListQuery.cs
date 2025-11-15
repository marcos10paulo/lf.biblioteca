using Lf.Biblioteca.Contract.AlunoContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries
{
    public interface IAlunoListQuery : IAbstractQuery<List<AlunoResponse>>
    {
    }
}
