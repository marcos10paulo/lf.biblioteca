using Lf.Library.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Lf.Biblioteca.Contract.RenovacaoContracts;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IRenovacaoRepository : 
        IBaseSaveRepository<Renovacao>,
        IBaseDeleteRepository<Renovacao>
    {

    }
}
