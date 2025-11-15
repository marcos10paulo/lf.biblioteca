using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity
{
    public partial class EmprestimoExemplar
    {
        public partial class Validator : AbstractValidator<EmprestimoExemplar>
        {
            public Validator()
            {
                RuleFor(x => x.EmprestimoId)
                    .GreaterThan(0).WithMessage(Errors.EmprestimoIdNaoInformado.Description)
                ;

                RuleFor(x => x.EmprestimoId)
                    .GreaterThan(0).WithMessage(Errors.ExemplarIdNaoInformado.Description)
                ;

                RuleFor(x => x.DataPrevistaDevolucao)
                    .GreaterThan(DateTime.MinValue).WithMessage(Errors.DataPrevistaDevolucaoNaoInformado.Description)
                ;

            }
        }
    }
}
