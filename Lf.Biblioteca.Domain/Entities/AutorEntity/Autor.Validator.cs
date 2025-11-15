using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.AutorEntity
{
    public partial class Autor
    {
        public partial class Validator : AbstractValidator<Autor>
        {
            public Validator()
            {
                RuleFor(x => x.Nome)
                    .MaximumLength(100).WithMessage(Errors.NomeTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.NomeNaoInformado.Description)
                ;

            }
        }
    }
}
