using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.LocalizacaoEntity
{
    public partial class Localizacao
    {
        public partial class Errors
        {
            public static Error DescricaoTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Localizacao.DescricaoTamanhoMaximo",
                    description: "Descricao  não pode conter mais que!");
            }

            public static Error DescricaoNaoInformado
            {
                get => Error.Validation(
                    code: "Localizacao.DescricaoNaoInformado",
                    description: "Descricao não foi informado!");
            }

            public static Error BlocoTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Localizacao.BlocoTamanhoMaximo",
                    description: "Bloco  não pode conter mais que!");
            }

            public static Error BlocoNaoInformado
            {
                get => Error.Validation(
                    code: "Localizacao.BlocoNaoInformado",
                    description: "Bloco não foi informado!");
            }

            public static Error SalaTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Localizacao.SalaTamanhoMaximo",
                    description: "Sala  não pode conter mais que!");
            }

        }
    }
}
