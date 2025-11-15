using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.ExemplarEntity
{
    public partial class Exemplar
    {
        public partial class Errors
        {
            public static Error LivroIdNaoInformado
            {
                get => Error.Validation(
                    code: "Exemplar.LivroIdNaoInformado",
                    description: "LivroId não foi informado!");
            }

            public static Error CodigoPatrimonioTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Exemplar.CodigoPatrimonioTamanhoMaximo",
                    description: "CodigoPatrimonio  não pode conter mais que!");
            }

            public static Error CodigoPatrimonioNaoInformado
            {
                get => Error.Validation(
                    code: "Exemplar.CodigoPatrimonioNaoInformado",
                    description: "CodigoPatrimonio não foi informado!");
            }

            public static Error LocalidadeIdNaoInformado
            {
                get => Error.Validation(
                    code: "Exemplar.LocalidadeIdNaoInformado",
                    description: "LocalizacaoId não foi informado!");
            }

            public static Error DisponivelNaoInformado
            {
                get => Error.Validation(
                    code: "Exemplar.DisponivelNaoInformado",
                    description: "Disponivel não foi informado!");
            }

			public static Error CodigoPatrimonioDuplicado
            {
                get => Error.Validation(
                code: "Livro.CodigoPatrimonioDuplicado",
                description: $"Existe código patrimonio duplicado!");
            }

			public static Func<string, Error> CodigoPatrimonioJaCadastrado =>
			
				codigo => Error.Validation(
				code: "Livro.CodigoPatrimonioJaCadastrado",
				description: $"Código patrimonio ({codigo}) já cadastrado!");

			public static Error ExemplarNaoEncontrado 
            {
                get => Error.NotFound(
				code: "Livro.ExemplarNaoEncontrado",
                description: $"Exemplar não encontrado!");
            }
	}
    }
}
