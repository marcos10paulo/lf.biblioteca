using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.RenovacaoEntity
{
    public partial class Renovacao
    {
        public partial class Errors
        {
            public static Error EmprestimoIdNaoInformado
            {
                get => Error.Validation(
                    code: "Renovacao.EmprestimoExemplarIdNaoInformado",
                    description: "Emprestimo de exemplar não foi informado!");
            }

            public static Error DataRenovacaoNaoInformado
            {
                get => Error.Validation(
                    code: "Renovacao.DataRenovacaoNaoInformado",
                    description: "DataRenovacao não foi informado!");
            }

            public static Error NovaDataPrevistaDevolucaoNaoInformado
            {
                get => Error.Validation(
                    code: "Renovacao.NovaDataPrevistaDevolucaoNaoInformado",
                    description: "NovaDataPrevistaDevolucao não foi informado!");
            }

        }
    }
}
