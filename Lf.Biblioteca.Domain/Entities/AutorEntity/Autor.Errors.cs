using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.AutorEntity
{
    public partial class Autor
    {
        public partial class Errors
        {
            public static Error NomeTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Autor.NomeTamanhoMaximo",
                    description: "Nome  não pode conter mais que!");
            }

            public static Error NomeNaoInformado
            {
                get => Error.Validation(
                    code: "Autor.NomeNaoInformado",
                    description: "Nome não foi informado!");
            }

        }
    }
}
