using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Contract.LocalizacaoContracts;

namespace Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Queries
{
    public class LocalizacaoGetQuery : AbstractQuery<int, LocalizacaoResponse>, ILocalizacaoGetQuery
    {
        private readonly ILocalizacaoRepository _repository;

        public LocalizacaoGetQuery(ILocalizacaoRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<LocalizacaoResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<LocalizacaoResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<LocalizacaoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
