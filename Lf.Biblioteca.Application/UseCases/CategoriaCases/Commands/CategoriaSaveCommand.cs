using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Commands;
using Lf.Biblioteca.Contract.CategoriaContracts;
using Lf.Biblioteca.Domain.Entities.CategoriaEntity;

namespace Lf.Biblioteca.Application.UseCases.CategoriaCases.Commands
{
    public class CategoriaSaveCommand : AbstractCommand<CategoriaRequest, CategoriaResponse>, ICategoriaSaveCommand
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaSaveCommand( 
            ICategoriaRepository repository
        )
        {
            _repository = repository;
        }

        protected override async Task<Result> Validate(CategoriaRequest request)
        {
            return Result.Success();
        }

        protected override async Task<Result<CategoriaResponse>> Execute(CategoriaRequest request)
        {
            var instanceCreate = Categoria.Create(
                request.Descricao,
                request.Ativo,
                request.Id
            );

            if (instanceCreate.IsFailure)
                return Result<CategoriaResponse>.Failure(instanceCreate.Errors);

            var createResult = await _repository.Save(instanceCreate.Value);

            if (createResult.IsFailure)
                return Result<CategoriaResponse>.Failure(createResult.Errors);

            var entity = createResult.Value;

            return Result<CategoriaResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
