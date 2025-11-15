using Lf.Library.ResultPattern;

namespace Lf.Biblioteca.Domain.Entities.CategoriaEntity
{
    public partial class Categoria
    {
        public partial class Errors
        {
            public static Error DescricaoTamanhoMaximo
            {
                get => Error.Validation(
                    code: "Categoria.DescricaoTamanhoMaximo",
                    description: "Descricao  não pode conter mais que!");
            }

            public static Error DescricaoNaoInformado
            {
                get => Error.Validation(
                    code: "Categoria.DescricaoNaoInformado",
                    description: "Descricao não foi informado!");
            }

            public static Error AtivoNaoInformado
            {
                get => Error.Validation(
                    code: "Categoria.AtivoNaoInformado",
                    description: "Ativo não foi informado!");
            }

        }
    }
}
