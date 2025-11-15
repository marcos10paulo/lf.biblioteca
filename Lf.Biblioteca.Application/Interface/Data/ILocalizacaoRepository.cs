using Lf.Library.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Lf.Biblioteca.Contract.LocalizacaoContracts;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface ILocalizacaoRepository : 
        IBaseSaveRepository<Localizacao>,
        IBaseDeleteRepository<Localizacao>,
        IBaseGetRepository<Localizacao>,
        IBaseListRepository<Localizacao>
    {

    }
}
