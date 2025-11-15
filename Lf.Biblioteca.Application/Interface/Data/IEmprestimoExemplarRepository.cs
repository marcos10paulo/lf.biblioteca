using Lf.Library.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IEmprestimoExemplarRepository : 
        IBaseGetRepository<EmprestimoExemplar>,
        IBaseSaveRepository<EmprestimoExemplar>,
        IBaseUpdateListRepository<EmprestimoExemplar>,
        IBaseListRepository<EmprestimoExemplar>
    {
        Task<Result<EmprestimoExemplar?>> GetDevolucaoPendente(int exemplarId);
		Task<Result<EmprestimoExemplar?>> GetDevolucaoPendente(string codigoPatrimonio);
	}
}
