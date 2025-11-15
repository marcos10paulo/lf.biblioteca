using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Lf.Library.Application.Interface.Data;

namespace Lf.Biblioteca.Application.Interface.Data
{
    public interface IAlunoRepository : 
        IBaseSaveRepository<Aluno>,
        IBaseDeleteRepository<Aluno>,
        IBaseGetRepository<Aluno>,
        IBaseListRepository<Aluno>
    {

    }
}
