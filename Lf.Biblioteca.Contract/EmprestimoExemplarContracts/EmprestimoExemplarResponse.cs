namespace Lf.Biblioteca.Contract.EmprestimoExemplarContracts
{
	public class EmprestimoExemplarResponse
	{
		public int Id { get; set; }
		public string CodigoPatrimonio { get; set; } = string.Empty;
		public string Titulo {get; set; } = string.Empty;
		public DateTime DataPrevistaDevolucao { get; set; }
		public DateTime NovaDataPrevistaDevolucao { get; set; }
		public string Situacao { get; set; } = string.Empty;
		public string Aluno { get; set; } = string.Empty;
	}
}
