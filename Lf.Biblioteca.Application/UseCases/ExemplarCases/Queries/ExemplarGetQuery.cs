using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.ExemplarCases.Queries;
using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.ExemplarCases.Queries
{
	public class ExemplarGetQuery : AbstractQuery<string, ExemplarResponse>, IExemplarGetQuery
	{
		private readonly IExemplarRepository _repository;

		public ExemplarGetQuery(IExemplarRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<ExemplarResponse>> Run(string input)
		{
			var getResult = await _repository.GetByCodigoPatrimonio(input);

			if (getResult.IsFailure)
				return Result<ExemplarResponse>.Failure(getResult.Errors);

			var exemplar = getResult.Value;			

			return Result<ExemplarResponse>.Success(exemplar?.ToResponse());
		}
	}
}
