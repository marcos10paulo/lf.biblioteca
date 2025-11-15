using Lf.Biblioteca.Domain.Entities.AutorEntity;
using Lf.Library.Application.Interface.Data;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IAutorRepository : 
        IBaseSaveRepository<Autor>,
        IBaseDeleteRepository<Autor>,
        IBaseGetRepository<Autor>,
        IBaseListRepository<Autor>
    {

    }
}
