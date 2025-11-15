using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Contract.EmprestimoContracts;
using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Lf.Library.ResultPattern;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
	public class EmprestimoRepository : BaseRepository<Emprestimo, ContextTemplate>, IEmprestimoRepository
	{

		public EmprestimoRepository(
			ContextTemplate context,
			ILoggerFactory loggerFactory,
			IFunctions functions,
			IGenericSaveRepository<Emprestimo> saveRepository,
			IGenericListRepository<Emprestimo> listRepository,
			IGenericGetRepository<Emprestimo> getRepository,
			IGenericDeleteRepository<Emprestimo> deleteRepository) : base(
				context,
				loggerFactory,
				functions,
				saveRepository,
				listRepository,
				getRepository,
				deleteRepository)
		{
		}
	}
}
