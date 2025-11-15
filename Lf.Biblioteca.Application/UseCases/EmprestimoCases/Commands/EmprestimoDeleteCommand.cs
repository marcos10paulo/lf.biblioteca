using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Commands
{
    public class EmprestimoDeleteCommand : AbstractCommand<int, bool>, IEmprestimoDeleteCommand
    {
        private readonly IEmprestimoRepository _repository;

        public EmprestimoDeleteCommand(IEmprestimoRepository repository)
        {
            _repository = repository;
        }

        protected override Task<Result> Validate(int request)
        {
            return base.Validate(request);
        }

        protected override async Task<Result<bool>> Execute(int request)
        {
            return await _repository.Delete(request);
        }
    }
}
