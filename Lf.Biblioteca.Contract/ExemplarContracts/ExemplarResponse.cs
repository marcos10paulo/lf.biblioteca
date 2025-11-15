namespace Lf.Biblioteca.Contract.ExemplarContracts
{
	public class ExemplarResponse
	{
		public int Id { get; set; }
		public string? Titulo { get; set; }
		public string CodigoPatrimonio { get; set; } = string.Empty;
		public int LocalizacaoId { get; set; } = 0;
		public string? LocalizacaoDescricao { get; set; }
		public bool Disponivel { get; set; }

	}
}
