using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Commands;
using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Biblioteca.Domain.Entities.AutorEntity;

namespace Lf.Biblioteca.Application.UseCases.AutorCases.Commands
{
    public class AutorSaveCommand : AbstractCommand<AutorRequest, AutorResponse>, IAutorSaveCommand
    {
        private readonly IAutorRepository _repository;

        public AutorSaveCommand( 
            IAutorRepository repository
        )
        {
            _repository = repository;
        }

        protected override async Task<Result> Validate(AutorRequest request)
        {
            return Result.Success();
        }

        protected override async Task<Result<AutorResponse>> Execute(AutorRequest request)
        {
            var instanceCreate = Autor.Create(
                request.Nome,
                request.Id
            );

            if (instanceCreate.IsFailure)
                return Result<AutorResponse>.Failure(instanceCreate.Errors);

            var saveResult = await _repository.Save(instanceCreate.Value);

            if (saveResult.IsFailure)
                return Result<AutorResponse>.Failure(saveResult.Errors);

            var entity = saveResult.Value;

            return Result<AutorResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
