using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity
{
    public partial class EmprestimoExemplar
    {
        public partial class Errors
        {
            public static Error EmprestimoIdNaoInformado
            {
                get => Error.Validation(
                    code: "EmprestimoLivro.EmprestimoIdNaoInformado",
                    description: "Empréstimo não foi informado!");
            }

            public static Error ExemplarIdNaoInformado
            {
                get => Error.Validation(
                    code: "EmprestimoLivro.ExemplarIdNaoInformado",
                    description: "Exemplar não foi informado!");
            }

            public static Error DataPrevistaDevolucaoNaoInformado
            {
                get => Error.Validation(
                    code: "EmprestimoLivro.DataPrevistaDevolucaoNaoInformado",
                    description: "Data prevista de devolução não foi informada!");
            }

            public static Func<string, Error> ExemplarJaEmprestado =>
			    aluno => Error.Validation(
                    code: "EmprestimoLivro.ExemplarJaEmprestado",
					description: $"Exemplar já emprestado para {aluno}!");

			public static Error DevolucaoNaoIdentificada {
                get => Error.Validation(
                    code: "EmprestimoLivro.DevolucaoNaoIdentificada",
                    description: "Nenhuma devolução pentende identificada para este exemplar!");
            }

		}
    }
}
