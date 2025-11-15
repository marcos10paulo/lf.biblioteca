using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Contract.RenovacaoContracts;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Commands
{
    public class RenovarCommand : AbstractCommand<RenovacaoRequest, bool>, IRenovarCommand
    {
        private readonly IRenovacaoRepository _repository;
        private readonly IEmprestimoExemplarRepository _emprestimoExemplarRepository;

		public RenovarCommand(
			IRenovacaoRepository repository,
			IEmprestimoExemplarRepository emprestimoExemplarRepository)
		{
			_repository = repository;
			_emprestimoExemplarRepository = emprestimoExemplarRepository;
		}

		protected override async Task<Result> Validate(RenovacaoRequest request)
        {
            return Result.Success();
        }

        protected override async Task<Result<bool>> Execute(RenovacaoRequest request)
        {
            foreach (var emprestimoExemplarId in request.EmprestimoExemplares)
            {
				var instanceCreate = Renovacao.Create(
					emprestimoExemplarId,
					DateTime.Today,
					DateTime.Today.AddDays(7)
				);

				if (instanceCreate.IsFailure)
					return Result<bool>.Failure(instanceCreate.Errors);

				var saveResult = await _repository.Save(instanceCreate.Value);

				if (saveResult.IsFailure)
					return Result<bool>.Failure(saveResult.Errors);

				var entity = saveResult.Value;

				var emprestimoExemplarResult = await _emprestimoExemplarRepository.Get(emprestimoExemplarId);

				if (emprestimoExemplarResult.IsFailure)
					return Result<bool>.Failure(emprestimoExemplarResult.Errors);

				var emprestimoExemplar = emprestimoExemplarResult.Value;

				emprestimoExemplar.SetDataPrevistaDevolucao(emprestimoExemplar.DataPrevistaDevolucao.AddDays(7));

				var updateEmprestimoExemplar = await _emprestimoExemplarRepository.Save(emprestimoExemplar);

				if (updateEmprestimoExemplar.IsFailure)
					return Result<bool>.Failure(updateEmprestimoExemplar.Errors);

			}            

			return Result<bool>.Success(true);
        }
    }
}
