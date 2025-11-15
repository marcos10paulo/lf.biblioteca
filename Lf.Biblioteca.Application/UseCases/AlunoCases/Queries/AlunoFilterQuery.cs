using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries;
using Lf.Biblioteca.Contract.AlunoContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.AlunoCases.Queries
{
    public class AlunoFilterQuery : AbstractQuery<string, List<AlunoResponse>>, IAlunoFilterQuery
    {
        private readonly IAlunoRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public AlunoFilterQuery(
			IAlunoRepository repository, 
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<AlunoResponse>>> Run(string filter)
        {
			var predicate = _searchExpressionBuilder.BuildPredicate<AlunoResponse>(filter.Trim() == "%" ? "" : filter);

			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<AlunoResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query
				.Select(c => new AlunoResponse()
				{
					Id = c.Id,
					Nome = c.Nome,
					Curso = c.Curso,
					Email = c.Email,
					Matricula = c.Matricula,
					Telefone = c.Telefone,
					DataNascimento = c.DataNascimento
				}).Where(predicate);

			return Result<List<AlunoResponse>>.Success(response.ToList());
        }
    }
}
