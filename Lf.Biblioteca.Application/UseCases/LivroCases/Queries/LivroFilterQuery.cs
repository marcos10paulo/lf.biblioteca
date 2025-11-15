using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Contract.LivroContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.LivroCases.Queries
{
	public class LivroFilterQuery : AbstractQuery<string, List<LivroResponse>>, ILivroFilterQuery
	{
		private readonly ILivroRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public LivroFilterQuery(
			ILivroRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<LivroResponse>>> Run(string filter)
		{
			var predicate = _searchExpressionBuilder.BuildPredicate<LivroResponse>(filter.Trim() == "%" ? "" : filter);

			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<LivroResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query.Select(c => new LivroResponse
			{
				Id = c.Id,
				Titulo = c.Titulo,
				ISBN = c.ISBN,
				Editora = c.Editora,
				AnoPublicacao = c.AnoPublicacao,
				QuantidadeTotal = 0,
				QuantidadeDisponivel = 0,
				CategoriaId = c.CategoriaId,
				CategoriaDescricao = c.Categoria.Descricao
			}).Where(predicate);

			return Result<List<LivroResponse>>.Success(response.ToList());
		}
	}
}
