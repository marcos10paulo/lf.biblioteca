using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.LivroAutorEntity
{
    public partial class LivroAutor
    {
        public partial class Validator : AbstractValidator<LivroAutor>
        {
            public Validator()
            {
                RuleFor(x => x.LivroId)
                    .GreaterThan(0).WithMessage(Errors.LivroIdNaoInformado.Description)
                ;

                RuleFor(x => x.AutorId)
                    .GreaterThan(0).WithMessage(Errors.AutorIdNaoInformado.Description)
                ;

            }
        }
    }
}
