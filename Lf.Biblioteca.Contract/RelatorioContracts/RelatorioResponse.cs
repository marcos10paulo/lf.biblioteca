using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.RelatorioContracts
{
	public class RelatorioResponse
	{
		public int Id { get; set; }
		[Searchable]
		public string Aluno { get; set; } = string.Empty;
		public DateTime Data { get; set; }
		[Searchable]
		public string Livro { get; set; } = string.Empty;
		[Searchable]
		public string CodigoPatrimonio { get; set; } = string.Empty;
		public DateTime DataPrevistaDevolucao { get; set; }		
		public DateTime? DataDevolucao { get; set; }
		public string Situacao { get; set; } = string.Empty;
	}
}
