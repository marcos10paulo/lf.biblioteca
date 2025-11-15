using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.CategoriaEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class CategoriaRepository : BaseRepository<Categoria, ContextTemplate>, ICategoriaRepository
    {
        public CategoriaRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory,
			IFunctions functions,
			IGenericSaveRepository<Categoria> saveRepository, 
            IGenericListRepository<Categoria> listRepository, 
            IGenericGetRepository<Categoria> getRepository, 
            IGenericDeleteRepository<Categoria> deleteRepository) : base(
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
