using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.RelatorioCases.Queries;
using Lf.Biblioteca.Contract.RelatorioContracts;
using Lf.Biblioteca.Domain.Extensions;
using Lf.Library.Application.Abstracts;
using Lf.Library.Application.Interface.SearchBuilder;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.RelatorioCases.Queries
{
	public class RelatorioQuery : AbstractQuery<RelatorioRequest, List<RelatorioResponse>>, IRelatorioQuery
	{
		private readonly IEmprestimoExemplarRepository _repository;
		private readonly ISearchExpressionBuilder _searchExpressionBuilder;

		public RelatorioQuery(
			IEmprestimoExemplarRepository repository,
			ISearchExpressionBuilder searchExpressionBuilder)
		{
			_repository = repository;
			_searchExpressionBuilder = searchExpressionBuilder;
		}

		public override async Task<Result<List<RelatorioResponse>>> Run(RelatorioRequest input)
		{
			var listResult = await _repository.List();

			if (listResult.IsFailure)
				return Result<List<RelatorioResponse>>.Failure(listResult.Errors);

			var query = listResult.Value;

			var response = query.Select(c => new RelatorioResponse()
			{
				Id = c.Id,
				Aluno = c.Emprestimo.Aluno.Nome,				
				CodigoPatrimonio = c.Exemplar.CodigoPatrimonio,
				Data = c.Emprestimo.DataEmprestimo,
				DataPrevistaDevolucao = c.DataPrevistaDevolucao,
				DataDevolucao = c.DataDevolucaoReal,
				Livro = c.Exemplar.Livro.Titulo,
				Situacao = c.DataDevolucaoReal != null
					? "Devolvido"
					: c.DataPrevistaDevolucao < DateTime.Today
						? "Atrasado" 
						: "Em Dia"

			});

			if (input.DataInicio != null)
				response = response.Where(w => w.Data.Date >= input.DataInicio.Value.Date);

			if (input.DataTermino != null)
				response = response.Where(w => w.Data.Date <= input.DataTermino.Value.Date);

			if (input.Situacao != Domain.Enums.Situacao.Todos)
				response = response.Where(w => w.Situacao == input.Situacao.GetDescription());

			if (!string.IsNullOrEmpty(input.Filtro)) 
			{
				var predicate = _searchExpressionBuilder.BuildPredicate<RelatorioResponse>(input.Filtro.Trim() == "%" ? "" : input.Filtro);

				response = response.Where(predicate);
			}

			return Result<List<RelatorioResponse>>.Success(response.ToList());
		}
	}
}
