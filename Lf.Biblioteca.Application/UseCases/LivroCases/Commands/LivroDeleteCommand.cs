using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.LivroCases.Commands
{
    public class LivroDeleteCommand : AbstractCommand<int, bool>, ILivroDeleteCommand
    {
        private readonly ILivroRepository _repository;

        public LivroDeleteCommand(ILivroRepository repository)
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
