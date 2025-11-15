	using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Queries;
using Lf.Biblioteca.Contract.AlunoContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.AlunoCases.Queries
{
	public class AlunoListQuery : AbstractQuery<List<AlunoResponse>>, IAlunoListQuery
	{
		private readonly IAlunoRepository _repository;

		public AlunoListQuery(IAlunoRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<List<AlunoResponse>>> Run()
		{
			var listReturn = await _repository.List();

			if (listReturn.IsFailure)
				return Result<List<AlunoResponse>>.Failure(listReturn.Errors);

			var list = listReturn.Value.Select(s => new AlunoResponse()
			{
				Id = s.Id,
				Matricula = s.Matricula,
				Nome = s.Nome,
				DataNascimento = s.DataNascimento,
			});

			return Result<List<AlunoResponse>>.Success(list.ToList());
		}
	}
}
