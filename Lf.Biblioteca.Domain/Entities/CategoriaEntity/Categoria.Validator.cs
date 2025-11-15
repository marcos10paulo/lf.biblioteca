using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.CategoriaEntity
{
    public partial class Categoria
    {
        public partial class Validator : AbstractValidator<Categoria>
        {
            public Validator()
            {
                RuleFor(x => x.Descricao)
                    .MaximumLength(50).WithMessage(Errors.DescricaoTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.DescricaoNaoInformado.Description)
                ;

                RuleFor(x => x.Ativo)
                    .NotNull().WithMessage(Errors.AtivoNaoInformado.Description)
                ;

            }
        }
    }
}
