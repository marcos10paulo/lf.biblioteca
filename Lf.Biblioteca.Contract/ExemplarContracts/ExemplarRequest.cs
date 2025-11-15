namespace Lf.Biblioteca.Contract.ExemplarContracts
{
	public class ExemplarRequest
	{
		public int Id { get; set; }
		public string CodigoPatrimonio { get; set; } = string.Empty;
		public int LocalizacaoId { get; set; }
		public bool Disponivel { get; set; }
	}
}
