using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.ResultPattern;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
	public class EmprestimoExemplarRepository : BaseRepository<EmprestimoExemplar, ContextTemplate>, IEmprestimoExemplarRepository
    {
        public EmprestimoExemplarRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IServiceProvider serviceProvider) : base(
                context, 
                loggerFactory, 
                functions,
				serviceProvider)
        {
        }

		public async Task<Result<EmprestimoExemplar?>> GetDevolucaoPendente(int exemplarId)
		{
			var query = _context.EmprestimoLivros.Where(w => w.ExemplarId == exemplarId && w.DataDevolucaoReal == null);

            return Result<EmprestimoExemplar?>.Success(await query.FirstOrDefaultAsync());
		}

		public async Task<Result<EmprestimoExemplar?>> GetDevolucaoPendente(string codigoPatrimonio)
		{
			var query = _context.EmprestimoLivros.Where(w => w.Exemplar.CodigoPatrimonio == codigoPatrimonio && w.DataDevolucaoReal == null);

			return Result<EmprestimoExemplar?>.Success(await query.FirstOrDefaultAsync());
		}
	}
}
