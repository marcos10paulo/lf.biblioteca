using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Contract.LivroContracts;

namespace Lf.Biblioteca.Application.UseCases.LivroCases.Queries
{
    public class LivroGetQuery : AbstractQuery<int, LivroResponse>, ILivroGetQuery
    {
        private readonly ILivroRepository _repository;

        public LivroGetQuery(ILivroRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<LivroResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<LivroResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<LivroResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
