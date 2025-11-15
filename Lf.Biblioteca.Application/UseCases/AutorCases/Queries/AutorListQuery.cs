using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AutorCases.Queries;
using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.AutorCases.Queries
{
	public class AutorListQuery : AbstractQuery<List<AutorResponse>>, IAutorListQuery
	{
		private readonly IAutorRepository _repository;

		public AutorListQuery(IAutorRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<List<AutorResponse>>> Run()
		{
			var listReturn = await _repository.List();

			if (listReturn.IsFailure)
				return Result<List<AutorResponse>>.Failure(listReturn.Errors);

			var list = listReturn.Value.Select(s => new AutorResponse()
			{
				Id = s.Id,
				Nome = s.Nome
			});

			return Result<List<AutorResponse>>.Success(list.ToList());
		}
	}
}
