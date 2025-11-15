using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Library.Application.Interface.Data;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface ILivroRepository : 
        IBaseSaveRepository<Livro>,
        IBaseDeleteRepository<Livro>,
        IBaseGetRepository<Livro>,
        IBaseListRepository<Livro>
    {
        Task<Result<Livro?>> GetByISBN(string iSBN);
    }
}
