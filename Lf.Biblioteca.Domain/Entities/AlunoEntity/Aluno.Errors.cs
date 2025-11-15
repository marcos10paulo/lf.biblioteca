using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.AlunoEntity
{
    public partial class Aluno
    {
        public partial class Errors
        {
            public static Error NomeTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Aluno.NomeTamanhoMaximo",
                    description: "Nome  não pode conter mais que!");
            }

            public static Error NomeNaoInformado
            {
                get => Error.Validation(
                    code: "Aluno.NomeNaoInformado",
                    description: "Nome não foi informado!");
            }

            public static Error MatriculaTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Aluno.MatriculaTamanhoMaximo",
                    description: "Matricula  não pode conter mais que!");
            }

            public static Error MatriculaNaoInformado
            {
                get => Error.Validation(
                    code: "Aluno.MatriculaNaoInformado",
                    description: "Matricula não foi informado!");
            }

            public static Error EmailTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Aluno.EmailTamanhoMaximo",
                    description: "Email  não pode conter mais que!");
            }

            public static Error EmailNaoInformado
            {
                get => Error.Validation(
                    code: "Aluno.EmailNaoInformado",
                    description: "Email não foi informado!");
            }

            public static Error TelefoneTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Aluno.TelefoneTamanhoMaximo",
                    description: "Telefone  não pode conter mais que!");
            }

            public static Error TelefoneNaoInformado
            {
                get => Error.Validation(
                    code: "Aluno.TelefoneNaoInformado",
                    description: "Telefone não foi informado!");
            }

            public static Error CursoTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Aluno.CursoTamanhoMaximo",
                    description: "Curso  não pode conter mais que!");
            }

            public static Error CursoNaoInformado
            {
                get => Error.Validation(
                    code: "Aluno.CursoNaoInformado",
                    description: "Curso não foi informado!");
            }

        }
    }
}
