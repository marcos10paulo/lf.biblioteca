using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.AutorContracts
{
    public class AutorResponse
    {
        public int Id { get; set; }

		[Searchable]
		public string Nome { get; set; }
    };
}
