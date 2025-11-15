using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Lf.Library.Application.Interface.Services;
using Lf.Library.Infra;
using Lf.Library.Infra.Interfaces;
using Microsoft.Extensions.Logging;

namespace Lf.Biblioteca.Infra.Repositories
{
    public class AlunoRepository : BaseRepository<Aluno, ContextTemplate>, IAlunoRepository
    {
        public AlunoRepository(
            ContextTemplate context, 
            ILoggerFactory loggerFactory, 
            IFunctions functions, 
            IGenericSaveRepository<Aluno> saveRepository, 
            IGenericListRepository<Aluno> listRepository, 
            IGenericGetRepository<Aluno> getRepository, 
            IGenericDeleteRepository<Aluno> deleteRepository) : base(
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