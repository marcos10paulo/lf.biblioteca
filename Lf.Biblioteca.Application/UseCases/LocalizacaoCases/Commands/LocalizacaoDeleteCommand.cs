using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Commands;

namespace Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Commands
{
    public class LocalizacaoDeleteCommand : AbstractCommand<int, bool>, ILocalizacaoDeleteCommand
    {
        private readonly ILocalizacaoRepository _repository;

        public LocalizacaoDeleteCommand(ILocalizacaoRepository repository)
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
