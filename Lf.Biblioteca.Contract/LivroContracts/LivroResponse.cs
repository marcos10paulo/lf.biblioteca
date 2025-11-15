using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.LivroContracts
{
    public class LivroResponse
    {
        public int Id { get; set; }
		[Searchable]
        public string Titulo { get; set; } = string.Empty;
		[Searchable]
		public string? ISBN { get; set; }
		[Searchable]
		public string Editora { get; set; } = string.Empty;
		public int AnoPublicacao { get; set; }
		public int QuantidadeTotal { get; set; }
		public int QuantidadeDisponivel { get; set; }
		public int CategoriaId { get; set; }
		[Searchable]
		public string? CategoriaDescricao { get; set; }
		public LivroAutorReponse[] Autores { get; set; } = [];
		public ExemplarResponse[] Exemplares { get; set; } = [];
	};

	public class LivroAutorReponse
	{
		public int Id { get; set; }
		public string Nome { get; set; } = string.Empty;
	}
}
