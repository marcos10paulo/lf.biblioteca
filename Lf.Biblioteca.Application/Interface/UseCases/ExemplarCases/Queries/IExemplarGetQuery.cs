using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.ExemplarCases.Queries
{
	public interface IExemplarGetQuery : IAbstractQuery<string, ExemplarResponse>
	{
	}
}
