using Lf.Biblioteca.Contract.ExemplarContracts;
using Lf.Biblioteca.Contract.RenovacaoContracts;
using Lf.Library.Domain.Attributes;

namespace Lf.Biblioteca.Contract.EmprestimoContracts
{
    public record EmprestimoResponse
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        [Searchable]
		public string? AlunoNome { get; set; }
		[Searchable]		
		public DateTime DataEmprestimo { get; set; }
        [Searchable]
        public bool Pendente { get; set; }
		[Searchable]
		public bool Vencido { get; set; }
		public ExemplarResponse[]? Exemplares { get; set; } = [];

    }
}
