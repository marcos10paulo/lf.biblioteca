using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Contract.CategoriaContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.CategoriaCases.Queries
{
	public class CategoriaFilterQuery : AbstractQuery<string, List<CategoriaResponse>>, ICategoriaFilterQuery
	{
		private readonly ICategoriaRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public CategoriaFilterQuery(
			ICategoriaRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<CategoriaResponse>>> Run(string filter)
		{
			var predicate = _searchExpressionBuilder.BuildPredicate<CategoriaResponse>(filter.Trim() == "%" ? "" : filter);

			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<CategoriaResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query.Select(c => new CategoriaResponse
			{
				Id = c.Id,
				Descricao = c.Descricao,
				Ativo = c.Ativo
			}).Where(predicate);

			return Result<List<CategoriaResponse>>.Success(response.ToList());
		}
	}
}
