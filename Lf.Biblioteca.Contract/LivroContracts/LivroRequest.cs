using Lf.Biblioteca.Contract.AutorContracts;
using Lf.Biblioteca.Contract.ExemplarContracts;

namespace Lf.Biblioteca.Contract.LivroContracts
{
	public class LivroRequest
	{
		public int Id { get; set; }
		public string Titulo { get; set; } = string.Empty;
		public string? ISBN { get; set; }
		public string Editora { get; set; } = string.Empty;
		public int AnoPublicacao { get; set; }
		public int CategoriaId { get; set; }
		public AutorRequest[] Autores { get; set; } = [];
		public ExemplarRequest[] Exemplares { get; set; } = [];
	}

	//public class ExemplarRequest
	//{
	//	public int Id { get; set; }
	//	public string CodigoPatrimonio { get; set; } = string.Empty;
	//	public int LocalizacaoId { get; set; }		
	//}
}
