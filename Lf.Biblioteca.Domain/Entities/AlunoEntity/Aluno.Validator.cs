using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.AlunoEntity
{
    public partial class Aluno
    {
        public partial class Validator : AbstractValidator<Aluno>
        {
            public Validator()
            {
                RuleFor(x => x.Nome)
                    .MaximumLength(100).WithMessage(Errors.NomeTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.NomeNaoInformado.Description)
                ;

                RuleFor(x => x.Matricula)
                    .MaximumLength(50).WithMessage(Errors.MatriculaTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.MatriculaNaoInformado.Description)
                ;

                RuleFor(x => x.Email)
                    .MaximumLength(150).WithMessage(Errors.EmailTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.EmailNaoInformado.Description)
                ;

                RuleFor(x => x.Telefone)
                    .MaximumLength(20).WithMessage(Errors.TelefoneTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.TelefoneNaoInformado.Description)
                ;

                RuleFor(x => x.Curso)
                    .MaximumLength(50).WithMessage(Errors.CursoTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.CursoNaoInformado.Description)
                ;

            }
        }
    }
}
