namespace Lf.Biblioteca.Contract.AlunoContracts
{
    public class AlunoRequest
    {
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Telefone { get; set; } = string.Empty;
		public string Curso { get; set; } = string.Empty;
        public DateTime? DataNascimento { get; set; }
		public int Id { get; set; }
    }
}
