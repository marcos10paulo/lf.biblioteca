using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.CategoriaCases.Commands
{
    public class CategoriaDeleteCommand : AbstractCommand<int, bool>, ICategoriaDeleteCommand
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaDeleteCommand(ICategoriaRepository repository)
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
