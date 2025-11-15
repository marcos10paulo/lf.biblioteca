using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.LivroAutorEntity
{
    public partial class LivroAutor
    {
        public partial class Errors
        {
            public static Error LivroIdNaoInformado
            {
                get => Error.Validation(
                    code: "LivroAutor.LivroIdNaoInformado",
                    description: "LivroId não foi informado!");
            }

            public static Error AutorIdNaoInformado
            {
                get => Error.Validation(
                    code: "LivroAutor.AutorIdNaoInformado",
                    description: "AutorId não foi informado!");
            }

        }
    }
}
