using Lf.Biblioteca.Domain.Entities.CategoriaEntity;
using Lf.Library.Application.Interface.Data;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface ICategoriaRepository : 
        IBaseSaveRepository<Categoria>,
        IBaseDeleteRepository<Categoria>,
        IBaseGetRepository<Categoria>,
        IBaseListRepository<Categoria>
    {

    }
}
