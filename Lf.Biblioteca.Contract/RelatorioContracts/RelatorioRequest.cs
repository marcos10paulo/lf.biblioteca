using Lf.Biblioteca.Domain.Enums;

namespace Lf.Biblioteca.Contract.RelatorioContracts
{
	public class RelatorioRequest
	{
		public string Filtro { get; set; } = string.Empty;
		public DateTime? DataInicio { get; set; }
		public DateTime? DataTermino { get; set; }
		public Situacao Situacao { get; set; }
	}
}
