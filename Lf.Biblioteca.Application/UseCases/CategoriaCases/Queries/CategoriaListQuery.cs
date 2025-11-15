using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.CategoriaCases.Queries;
using Lf.Biblioteca.Contract.CategoriaContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.CategoriaCases.Queries
{
	public class CategoriaListQuery : AbstractQuery<List<CategoriaResponse>>, ICategoriaListQuery
	{
		private readonly ICategoriaRepository _repository;

		public CategoriaListQuery(ICategoriaRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<List<CategoriaResponse>>> Run()
		{
			var listReturn = await _repository.List();

			if (listReturn.IsFailure)
				return Result<List<CategoriaResponse>>.Failure(listReturn.Errors);

			var list = listReturn.Value.Where(w => w.Ativo).Select(s => new CategoriaResponse()
			{
				Id = s.Id,
				Descricao = s.Descricao
			});

			return Result<List<CategoriaResponse>>.Success(list.ToList());
		}
	}
}
