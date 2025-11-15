using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.AutorCases.Commands
{
    public class AutorDeleteCommand : AbstractCommand<int, bool>, IAutorDeleteCommand
    {
        private readonly IAutorRepository _repository;

        public AutorDeleteCommand(IAutorRepository repository)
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
