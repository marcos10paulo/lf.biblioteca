using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class LocalizacaoRepository : BaseRepository<Localizacao, ContextTemplate>, ILocalizacaoRepository
    {
        public LocalizacaoRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IGenericSaveRepository<Localizacao> saveRepository, 
            IGenericListRepository<Localizacao> listRepository, 
            IGenericGetRepository<Localizacao> getRepository, 
            IGenericDeleteRepository<Localizacao> deleteRepository) : base(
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
