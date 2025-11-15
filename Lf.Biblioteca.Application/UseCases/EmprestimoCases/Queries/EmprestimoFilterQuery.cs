using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Queries;
using Lf.Biblioteca.Contract.EmprestimoContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Queries
{
	public class EmprestimoFilterQuery : AbstractQuery<string, List<EmprestimoResponse>>, IEmprestimoFilterQuery
	{
		private readonly IEmprestimoRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public EmprestimoFilterQuery(
			IEmprestimoRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<EmprestimoResponse>>> Run(string filter)
		{
			var predicate = _searchExpressionBuilder.BuildPredicate<EmprestimoResponse>(filter.Trim() == "%" ? "" : filter);

			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<EmprestimoResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query.Select(entity => new EmprestimoResponse()
			{
				Id = entity.Id,
				AlunoId = entity.AlunoId,
				AlunoNome = entity.Aluno.Nome,
				DataEmprestimo = entity.DataEmprestimo,
				Pendente = entity.EmprestimoExemplar.Any(a => a.DataDevolucaoReal == null),
				Vencido = entity.EmprestimoExemplar.Any(a => a.DataPrevistaDevolucao <= DateTime.Today),
			}).Where(predicate);

			return Result<List<EmprestimoResponse>>.Success(response.ToList());
		}
	}
}
