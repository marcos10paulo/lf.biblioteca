using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.CategoriaContracts
{
    public class CategoriaResponse
    {
        public int Id { get; set; }

        [Searchable]
        public string Descricao { get; set; }

		[Searchable]
		public bool Ativo { get; set; }
    }
}
