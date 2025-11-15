using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.LocalizacaoEntity
{
    public partial class Localizacao
    {
        public partial class Validator : AbstractValidator<Localizacao>
        {
            public Validator()
            {
                RuleFor(x => x.Descricao)
                    .MaximumLength(200).WithMessage(Errors.DescricaoTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.DescricaoNaoInformado.Description)
                ;

                RuleFor(x => x.Bloco)
                    .MaximumLength(20).WithMessage(Errors.BlocoTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.BlocoNaoInformado.Description)
                ;

                RuleFor(x => x.Sala)
                    .MaximumLength(20).WithMessage(Errors.SalaTamanhoMaximo.Description)
                ;

                RuleFor(x => x.Observacao)
                ;

            }
        }
    }
}
