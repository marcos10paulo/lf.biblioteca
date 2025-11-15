using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.AutorEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class AutorRepository : BaseRepository<Autor, ContextTemplate>, IAutorRepository
    {
        public AutorRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory,
			IFunctions functions,
			IGenericSaveRepository<Autor> saveRepository, 
            IGenericListRepository<Autor> listRepository, 
            IGenericGetRepository<Autor> getRepository, 
            IGenericDeleteRepository<Autor> deleteRepository) : base(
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
