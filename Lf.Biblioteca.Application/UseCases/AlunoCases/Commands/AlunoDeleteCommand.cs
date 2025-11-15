using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.AlunoCases.Commands
{
    public class AlunoDeleteCommand : AbstractCommand<int, bool>, IAlunoDeleteCommand
    {
        private readonly IAlunoRepository _repository;

        public AlunoDeleteCommand(IAlunoRepository repository)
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
