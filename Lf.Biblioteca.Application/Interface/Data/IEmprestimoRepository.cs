using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Library.Application.Interface.Data;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IEmprestimoRepository : 
        IBaseSaveRepository<Emprestimo>,
        IBaseDeleteRepository<Emprestimo>,
        IBaseGetRepository<Emprestimo>,
        IBaseListRepository<Emprestimo>
    {

    }
}
