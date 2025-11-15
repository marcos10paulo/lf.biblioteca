using Lf.Biblioteca.Contract.RelatorioContracts;
using Lf.Library.Application.Interface.Abstracts;

namespace Lf.Biblioteca.Application.Interface.UseCases.RelatorioCases.Queries
{
	public interface IRelatorioQuery : IAbstractQuery<RelatorioRequest, List<RelatorioResponse>>
	{
	}
}
