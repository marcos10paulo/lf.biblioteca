using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class LivroAutorRepository : BaseRepository<LivroAutor, ContextTemplate>, ILivroAutorRepository
    {
        public LivroAutorRepository(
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
    }
}
