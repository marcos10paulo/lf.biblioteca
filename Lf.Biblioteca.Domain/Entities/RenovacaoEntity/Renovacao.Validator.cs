using FluentValidation;

namespace Lf.Biblioteca.Domain.Entities.RenovacaoEntity
{
    public partial class Renovacao
    {
        public partial class Validator : AbstractValidator<Renovacao>
        {
            public Validator()
            {
                RuleFor(x => x.EmprestimoExemplarId)
                    .GreaterThan(0).WithMessage(Errors.EmprestimoIdNaoInformado.Description)
                ;

                RuleFor(x => x.DataRenovacao)
                    .GreaterThan(DateTime.MinValue).WithMessage(Errors.DataRenovacaoNaoInformado.Description)
                ;

                RuleFor(x => x.NovaDataPrevistaDevolucao)
                    .GreaterThan(DateTime.MinValue).WithMessage(Errors.NovaDataPrevistaDevolucaoNaoInformado.Description)
                ;

            }
        }
    }
}
