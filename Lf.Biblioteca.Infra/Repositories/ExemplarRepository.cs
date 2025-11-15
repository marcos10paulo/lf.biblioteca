using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.ResultPattern;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class ExemplarRepository : BaseRepository<Exemplar, ContextTemplate>, IExemplarRepository
    {
        public ExemplarRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IServiceProvider serviceProvider) : base(
                context, 
                loggerFactory, 
                functions,
				serviceProvider)
        { }

		public async Task<Result<Exemplar?>> GetByCodigoPatrimonio(string codigoPatrimonio)
		{
            var query = _context.Exemplares.Where(w => w.CodigoPatrimonio == codigoPatrimonio);

			return Result<Exemplar?>.Success(await query.FirstOrDefaultAsync());
		}
	}
}
