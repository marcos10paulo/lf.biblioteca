using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoEntity
{
    public partial class Emprestimo
    {
        public partial class Validator : AbstractValidator<Emprestimo>
        {
            public Validator()
            {
                RuleFor(x => x.AlunoId)
                    .GreaterThan(0).WithMessage(Errors.AlunoIdNaoInformado.Description)
                ;

                RuleFor(x => x.DataEmprestimo)
                    .GreaterThan(DateTime.MinValue).WithMessage(Errors.DataEmprestimoNaoInformado.Description)
                ;
            }
        }
    }
}
