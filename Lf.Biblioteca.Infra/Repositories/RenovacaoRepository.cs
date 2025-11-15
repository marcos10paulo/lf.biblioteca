using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class RenovacaoRepository : BaseRepository<Renovacao, ContextTemplate>, IRenovacaoRepository
    {
        public RenovacaoRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IServiceProvider serviceProvider
            ) : base(
                context, 
                loggerFactory, 
                functions,
				serviceProvider 
                )
        {
        }
    }
}
