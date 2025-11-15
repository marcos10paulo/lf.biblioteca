using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries;
using Lf.Biblioteca.Contract.AlunoContracts;

namespace Lf.Biblioteca.Application.UseCases.AlunoCases.Queries
{
    public class AlunoGetQuery : AbstractQuery<int, AlunoResponse>, IAlunoGetQuery
    {
        private readonly IAlunoRepository _repository;

        public AlunoGetQuery(IAlunoRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<AlunoResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<AlunoResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<AlunoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
