using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoExemplarCases.Queries;
using Lf.Biblioteca.Contract.EmprestimoExemplarContracts;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoExemplarCases.Queries
{
	public class EmprestimoExemplarGetQuery : AbstractQuery<string, EmprestimoExemplarResponse>, IEmprestimoExemplarGetQuery
	{
		private readonly IEmprestimoExemplarRepository _emprestimoExemplarRepository;

		public EmprestimoExemplarGetQuery(IEmprestimoExemplarRepository emprestimoExemplarRepository)
		{
			_emprestimoExemplarRepository = emprestimoExemplarRepository;
		}

		public override async Task<Result<EmprestimoExemplarResponse>> Run(string input)
		{
			var getResult = await _emprestimoExemplarRepository.GetDevolucaoPendente(input);

			if (getResult.IsFailure)
				return Result<EmprestimoExemplarResponse>.Failure(getResult.Errors);

			var emprestimoExemplar = getResult.Value;

			if (emprestimoExemplar == null)
				return Result<EmprestimoExemplarResponse>.Failure(EmprestimoExemplar.Errors.DevolucaoNaoIdentificada);

			return Result<EmprestimoExemplarResponse>.Success(new EmprestimoExemplarResponse()
			{
				Id = emprestimoExemplar.Id,
				CodigoPatrimonio = emprestimoExemplar.Exemplar.CodigoPatrimonio,
				DataPrevistaDevolucao = emprestimoExemplar.DataPrevistaDevolucao,
				NovaDataPrevistaDevolucao = DateTime.Today.AddDays(7),
				Titulo = emprestimoExemplar.Exemplar.Livro.Titulo,
				Situacao = emprestimoExemplar.DataPrevistaDevolucao < DateTime.Today ? "Atrasado" : "Em Dia",
				Aluno = emprestimoExemplar.Emprestimo.Aluno.Nome
			});
		}
	}
}
