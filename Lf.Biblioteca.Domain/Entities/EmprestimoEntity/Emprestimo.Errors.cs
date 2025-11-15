using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoEntity
{
    public partial class Emprestimo
    {
        public partial class Errors
        {
            public static Error AlunoIdNaoInformado
            {
                get => Error.Validation(
                    code: "Emprestimo.AlunoIdNaoInformado",
                    description: "AlunoId não foi informado!");
            }

            public static Error DataEmprestimoNaoInformado
            {
                get => Error.Validation(
                    code: "Emprestimo.DataEmprestimoNaoInformado",
                    description: "DataEmprestimo não foi informado!");
            }

        }
    }
}
