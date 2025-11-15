using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Contract.CategoriaContracts;

namespace Lf.Biblioteca.Application.UseCases.CategoriaCases.Queries
{
    public class CategoriaGetQuery : AbstractQuery<int, CategoriaResponse>, ICategoriaGetQuery
    {
        private readonly ICategoriaRepository _repository;

        public CategoriaGetQuery(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<CategoriaResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<CategoriaResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<CategoriaResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
