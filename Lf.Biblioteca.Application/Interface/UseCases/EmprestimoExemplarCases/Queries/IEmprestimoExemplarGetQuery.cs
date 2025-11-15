using Lf.Biblioteca.Contract.EmprestimoExemplarContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.EmprestimoExemplarCases.Queries
{
	public interface IEmprestimoExemplarGetQuery : IAbstractQuery<string, EmprestimoExemplarResponse>
	{
	}
}
