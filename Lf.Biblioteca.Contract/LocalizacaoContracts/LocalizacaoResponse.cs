using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.LocalizacaoContracts
{
    public record LocalizacaoResponse
    {
        public int Id { get; set; }
        [Searchable]
        public string Descricao { get; set; } = string.Empty;
		[Searchable]
		public string Bloco { get; set; } = string.Empty;
		[Searchable]
		public string? Sala { get; set; }
        public string? Observacao { get; set; }    }
}
