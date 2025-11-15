using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.AutorCases.Queries
{
	public class AutorFilterQuery : AbstractQuery<string, List<AutorResponse>>, IAutorFilterQuery
	{
		private readonly IAutorRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public AutorFilterQuery(
			IAutorRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<AutorResponse>>> Run(string filter)
		{
			throw new NotImplementedException();
		}
	}
}
