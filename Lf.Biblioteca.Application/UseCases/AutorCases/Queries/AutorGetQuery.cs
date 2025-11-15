using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Contract.AutorContracts;

namespace Lf.Biblioteca.Application.UseCases.AutorCases.Queries
{
    public class AutorGetQuery : AbstractQuery<int, AutorResponse>, IAutorGetQuery
    {
        private readonly IAutorRepository _repository;

        public AutorGetQuery(IAutorRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<AutorResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<AutorResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<AutorResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
