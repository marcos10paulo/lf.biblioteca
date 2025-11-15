using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Commands;
using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;

namespace Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Commands
{
    public class LocalizacaoSaveCommand : AbstractCommand<LocalizacaoRequest, LocalizacaoResponse>, ILocalizacaoSaveCommand
    {
        private readonly ILocalizacaoRepository _repository;

        public LocalizacaoSaveCommand( 
            ILocalizacaoRepository repository
        )
        {
            _repository = repository;
        }

        protected override async Task<Result> Validate(LocalizacaoRequest request)
        {
            return Result.Success();
        }

        protected override async Task<Result<LocalizacaoResponse>> Execute(LocalizacaoRequest request)
        {

            var instanceCreate = Localizacao.Create(
                request.Descricao,
                request.Bloco,
                request.Sala,
                request.Observacao,
                request.Id
            );

            if (instanceCreate.IsFailure)
                return Result<LocalizacaoResponse>.Failure(instanceCreate.Errors);

            var saveResult = await _repository.Save(instanceCreate.Value);

            if (saveResult.IsFailure)
                return Result<LocalizacaoResponse>.Failure(saveResult.Errors);

            var entity = saveResult.Value;

            return Result<LocalizacaoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
