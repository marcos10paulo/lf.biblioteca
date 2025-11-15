using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.LivroEntity
{
    public partial class Livro
    {
        public partial class Errors
        {
            public static Error TituloTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Livro.TituloTamanhoMaximo",
                    description: "Titulo  não pode conter mais que!");
            }

            public static Error TituloNaoInformado
            {
                get => Error.Validation(
                    code: "Livro.TituloNaoInformado",
                    description: "Titulo não foi informado!");
            }

            public static Error ISBNTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Livro.ISBNTamanhoMaximo",
                    description: "ISBN  não pode conter mais que!");
            }

            public static Error EditoraTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Livro.EditoraTamanhoMaximo",
                    description: "Editora  não pode conter mais que!");
            }

            public static Error EditoraNaoInformado
            {
                get => Error.Validation(
                    code: "Livro.EditoraNaoInformado",
                    description: "Editora não foi informado!");
            }

            public static Error AnoPublicacaoNaoInformado
            {
                get => Error.Validation(
                    code: "Livro.AnoPublicacaoNaoInformado",
                    description: "AnoPublicacao não foi informado!");
            }            

            public static Error CategoriaIdNaoInformado
            {
                get => Error.Validation(
                    code: "Livro.CategoriaIdNaoInformado",
                    description: "CategoriaId não foi informado!");
            }

            public static Func<string, Error> ISBNJaCadastradoEmOutroLivro =>
		        titulo => Error.Validation(
			    code: "Livro.ISBNJaCadastradoEmOutroLivro",
			    description: $"O ISBN já está cadastrado no livro {titulo}!");
        }
    }
}
