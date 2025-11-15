using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.AlunoContracts
{
    public record AlunoResponse
    {
        public int Id { get; set; }
        [Searchable]
        public string Nome { get; set; } = string.Empty;
		[Searchable]
		public string Matricula { get; set; } = string.Empty;
		[Searchable]
		public string Email { get; set; } = string.Empty;
		[Searchable]
		public string Telefone { get; set; } = string.Empty;
		[Searchable]
		public string Curso { get; set; } = string.Empty;
		[Searchable]
		public DateTime? DataNascimento { get; set; }
	}
}
