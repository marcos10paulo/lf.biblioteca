using Lf.Library.Application.Interface.Abstracts;
using Lf.Biblioteca.Contract.EmprestimoContracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Queries
{
    public interface IEmprestimoGetQuery :IAbstractQuery<int, EmprestimoResponse>
    {
    }
}
