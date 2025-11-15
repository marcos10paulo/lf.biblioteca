using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.EmprestimoCases.Commands;
using Lf.Biblioteca.Contract.EmprestimoContracts;
using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Application.UseCases.EmprestimoCases.Commands
{
    public class EmprestimoSaveCommand : AbstractCommand<EmprestimoRequest, EmprestimoResponse>, IEmprestimoSaveCommand
    {
        private readonly IEmprestimoRepository _repository;
        private readonly IEmprestimoExemplarRepository _emprestimoExemplarRepository;
        

		public EmprestimoSaveCommand(
			IEmprestimoRepository repository,
			IEmprestimoExemplarRepository emprestimoExemplarRepository)
		{
			_repository = repository;
			_emprestimoExemplarRepository = emprestimoExemplarRepository;
		}

		protected override async Task<Result> Validate(EmprestimoRequest request)
        {
            foreach (var item in request.Exemplares)
            {
                var devolucaoPendenteResult = await _emprestimoExemplarRepository.GetDevolucaoPendente(item.ExemplarId);

                if (devolucaoPendenteResult.IsFailure)
                    return Result.Failure(devolucaoPendenteResult.Errors);

                var emprestimoExemplar = devolucaoPendenteResult.Value;

                if (emprestimoExemplar != null)
                    return Result.Failure(EmprestimoExemplar.Errors.ExemplarJaEmprestado(emprestimoExemplar.Emprestimo.Aluno.Nome));
			}

			return Result.Success();
        }

        protected override async Task<Result<EmprestimoResponse>> Execute(EmprestimoRequest request)
        {
            var instanceCreate = Emprestimo.Create(
                request.AlunoId,
                DateTime.Now
            );

            if (instanceCreate.IsFailure)
                return Result<EmprestimoResponse>.Failure(instanceCreate.Errors);

            var saveResult = await _repository.Save(instanceCreate.Value);

            if (saveResult.IsFailure)
                return Result<EmprestimoResponse>.Failure(saveResult.Errors);

            var entity = saveResult.Value;

            entity.EmprestimoExemplar = new List<EmprestimoExemplar>();

            foreach (var item in request.Exemplares)
            {
                var emprestimoExemplarInstance = EmprestimoExemplar.Create(
                    entity.Id,
                    item.ExemplarId,
                    DateTime.Today.AddDays(7),
                    null);

                if (emprestimoExemplarInstance.IsFailure)
                    return Result<EmprestimoResponse>.Failure(emprestimoExemplarInstance.Errors);

                entity.EmprestimoExemplar.Add(emprestimoExemplarInstance.Value);
			}

            var updateListResult = await _emprestimoExemplarRepository.Update(entity.EmprestimoExemplar, f => f.EmprestimoId == entity.Id);

            if (updateListResult.IsFailure)
                return Result<EmprestimoResponse>.Failure(updateListResult.Errors);

            return Result<EmprestimoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
