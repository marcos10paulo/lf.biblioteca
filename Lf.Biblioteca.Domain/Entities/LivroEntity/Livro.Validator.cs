using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.LivroEntity
{
    public partial class Livro
    {
        public partial class Validator : AbstractValidator<Livro>
        {
            public Validator()
            {
                RuleFor(x => x.Titulo)
                    .MaximumLength(100).WithMessage(Errors.TituloTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.TituloNaoInformado.Description)
                ;

                RuleFor(x => x.ISBN)
                    .MaximumLength(13).WithMessage(Errors.ISBNTamanhoMaximo.Description)
                ;

                RuleFor(x => x.Editora)
                    .MaximumLength(50).WithMessage(Errors.EditoraTamanhoMaximo.Description)
                    .NotEmpty().WithMessage(Errors.EditoraNaoInformado.Description)
                ;

                RuleFor(x => x.AnoPublicacao)
                    .GreaterThan(0).WithMessage(Errors.AnoPublicacaoNaoInformado.Description)
                ;

                RuleFor(x => x.CategoriaId)
                    .GreaterThan(0).WithMessage(Errors.CategoriaIdNaoInformado.Description)
                ;

            }
        }
    }
}
