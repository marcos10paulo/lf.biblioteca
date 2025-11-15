using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Queries
{
	public class LocalizacaoFilterQuery : AbstractQuery<string, List<LocalizacaoResponse>>, ILocalizacaoFilterQuery
	{
		private readonly ILocalizacaoRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public LocalizacaoFilterQuery(
			ILocalizacaoRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<LocalizacaoResponse>>> Run(string filter)
		{
			var predicate = _searchExpressionBuilder.BuildPredicate<LocalizacaoResponse>(filter.Trim() == "%" ? "" : filter);

			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<LocalizacaoResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query.Select(c => new LocalizacaoResponse()
			{
				Id = c.Id,
				Bloco = c.Bloco,
				Descricao = c.Descricao,
				Observacao = c.Observacao,
				Sala = c.Sala
			}).Where(predicate);

			return Result<List<LocalizacaoResponse>>.Success(response.ToList());
		}
	}
}
