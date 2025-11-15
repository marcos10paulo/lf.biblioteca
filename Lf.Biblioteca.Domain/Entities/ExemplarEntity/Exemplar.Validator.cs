using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.ExemplarEntity
{
    public partial class Exemplar
    {
        public partial class Validator : AbstractValidator<Exemplar>
        {
            public Validator()
            {
                RuleFor(x => x.LivroId)
                    .GreaterThan(0).WithMessage(Errors.LivroIdNaoInformado.Description)
                ;

                RuleFor(x => x.CodigoPatrimonio)
                    .MaximumLength(50).WithMessage(Errors.CodigoPatrimonioTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.CodigoPatrimonioNaoInformado.Description)
                ;

                RuleFor(x => x.LocalizacaoId)
                    .GreaterThan(0).WithMessage(Errors.LocalidadeIdNaoInformado.Description)
                ;

                RuleFor(x => x.Disponivel)
                    .NotNull().WithMessage(Errors.DisponivelNaoInformado.Description)
                ;

            }
        }
    }
}
