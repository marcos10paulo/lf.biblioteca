using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Queries;
using Lf.Biblioteca.Contract.EmprestimoContracts;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Queries
{
    public class EmprestimoGetQuery : AbstractQuery<int, EmprestimoResponse>, IEmprestimoGetQuery
    {
        private readonly IEmprestimoRepository _repository;

        public EmprestimoGetQuery(IEmprestimoRepository repository)
        {
            _repository = repository;
        }

        public override async Task<Result<EmprestimoResponse>> Run(int input)
        {
            var getResult = await _repository.Get(input);

            if (getResult.IsFailure)
                return Result<EmprestimoResponse>.Failure(getResult.Errors);

            var entity = getResult.Value;

            return Result<EmprestimoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
