using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Contract.DevolverContracts;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Commands
{
	public class DevolverCommand : AbstractCommand<DevolverRequest, bool>, IDevolverCommand
	{
		private readonly IEmprestimoExemplarRepository _emprestimoExemplarRepository;

		public DevolverCommand(IEmprestimoExemplarRepository emprestimoExemplarRepository)
		{
			_emprestimoExemplarRepository = emprestimoExemplarRepository;
		}

		protected override async Task<Result<bool>> Execute(DevolverRequest request)
		{
			foreach (var emprestimoExemplarId in request.EmprestimoExemplares)
			{
				var getResult = await _emprestimoExemplarRepository.Get(emprestimoExemplarId);

				if (getResult.IsFailure)
					return Result<bool>.Failure(getResult.Errors);

				var emprestimoExemplar = getResult.Value;

				emprestimoExemplar.SetDataDevolucao(DateTime.Today);

				var updateResult = await _emprestimoExemplarRepository.Save(emprestimoExemplar);

				if (updateResult.IsFailure)
					return Result<bool>.Failure(updateResult.Errors);
			}

			return Result<bool>.Success(true);
		}
	}
}
