using Lf.Library.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IExemplarRepository : 
        IBaseUpdateListRepository<Exemplar>,
        IBaseListRepository<Exemplar>
    {
        Task<Result<Exemplar?>> GetByCodigoPatrimonio(string codigoPatrimonio);        
    }
}
