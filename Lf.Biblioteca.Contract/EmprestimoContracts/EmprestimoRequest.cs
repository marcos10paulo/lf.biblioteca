namespace Lf.Biblioteca.Contract.EmprestimoContracts
{
    public class EmprestimoRequest
    {
        public int AlunoId { get; set; }
        public EmprestimoExemplarRequest[] Exemplares { get; set; } = [];
    }

    public class EmprestimoExemplarRequest
    {
        public int ExemplarId { get; set; }
    }
}
