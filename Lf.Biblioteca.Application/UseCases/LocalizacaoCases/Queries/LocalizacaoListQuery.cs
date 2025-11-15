using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.LocalizacaoCases.Queries;
using Lf.Biblioteca.Contract.LocalizacaoContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.LocalizacaoCases.Queries
{
	public class LocalizacaoListQuery : AbstractQuery<List<LocalizacaoResponse>>, ILocalizacaoListQuery
	{
		private readonly ILocalizacaoRepository _repository;

		public LocalizacaoListQuery(ILocalizacaoRepository repository)
		{
			_repository = repository;
		}

		public override async Task<Result<List<LocalizacaoResponse>>> Run()
		{
			var listReturn = await _repository.List();

			if (listReturn.IsFailure)
				return Result<List<LocalizacaoResponse>>.Failure(listReturn.Errors);

			var list = listReturn.Value.Select(s => new LocalizacaoResponse()
			{
				Id = s.Id,
				Bloco = s.Bloco,
				Descricao = s.Descricao,
				Sala = s.Sala
			});

			return Result<List<LocalizacaoResponse>>.Success(list.ToList());
		}
	}
}
