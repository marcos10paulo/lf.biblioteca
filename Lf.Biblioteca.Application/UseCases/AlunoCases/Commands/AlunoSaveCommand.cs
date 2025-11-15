using Lf.Library.Application.Abstracts;
using Lf.Library.ResultPattern;
using Lf.Biblioteca.Application.Interface.Data;
using Lf.Biblioteca.Application.Interface.UseCases.AlunoCases.Commands;
using Lf.Biblioteca.Contract.AlunoContracts;
using Lf.Biblioteca.Domain.Entities.AlunoEntity;

namespace Lf.Biblioteca.Application.UseCases.AlunoCases.Commands
{
    public class AlunoSaveCommand : AbstractCommand<AlunoRequest, AlunoResponse>, IAlunoSaveCommand
    {
        private readonly IAlunoRepository _repository;

        public AlunoSaveCommand( 
            IAlunoRepository repository
        )
        {
            _repository = repository;
        }

        protected override async Task<Result> Validate(AlunoRequest request)
        {
            return Result.Success();
        }

        protected override async Task<Result<AlunoResponse>> Execute(AlunoRequest request)
        {

            var instanceCreate = Aluno.Create(
                request.Nome,
                request.Matricula,
                request.Email,
                request.Telefone,
                request.Curso,
                request.DataNascimento,
                request.Id
            );

            if (instanceCreate.IsFailure)
                return Result<AlunoResponse>.Failure(instanceCreate.Errors);

            var saveResult = await _repository.Save(instanceCreate.Value);

            if (saveResult.IsFailure)
                return Result<AlunoResponse>.Failure(saveResult.Errors);

            var entity = saveResult.Value;

            return Result<AlunoResponse>.Success(
                entity.ToResponse()
            );
        }
    }
}
