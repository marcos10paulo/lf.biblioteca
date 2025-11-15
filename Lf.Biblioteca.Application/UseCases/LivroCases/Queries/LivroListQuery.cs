using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LivroCases.Queries;
using Lf.Biblioteca.Contract.LivroContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.LivroCases.Queries
{
	public class LivroListQuery : AbstractQuery<List<LivroResponse>>, ILivroListQuery
	{
		private readonly ILivroRepository _repository;

		public LivroListQuery(ILivroRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<List<LivroResponse>>> Run()
		{
			var listReturn = await _repository.List();

			if (listReturn.IsFailure)
				return Result<List<LivroResponse>>.Failure(listReturn.Errors);

			var list = listReturn.Value.Select(s => s.ToResponse());

			return Result<List<LivroResponse>>.Success(list.ToList());
		}
	}
}
