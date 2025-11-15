using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Lf.Library.ResultPattern;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class LivroRepository : BaseRepository<Livro, ContextTemplate>, ILivroRepository
    {
        public LivroRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IGenericSaveRepository<Livro> saveRepository, 
            IGenericListRepository<Livro> listRepository, 
            IGenericGetRepository<Livro> getRepository, 
            IGenericDeleteRepository<Livro> deleteRepository) : base(
                context, 
                loggerFactory, 
                functions, 
                saveRepository, 
                listRepository, 
                getRepository, 
                deleteRepository)
        {
        }

		public async Task<Result<Livro?>> GetByISBN(string iSBN)
		{
            var query = _context.Livros.Where(w => w.ISBN == iSBN);

            return Result<Livro?>.Success(await query.FirstOrDefaultAsync());
		}
	}
}
