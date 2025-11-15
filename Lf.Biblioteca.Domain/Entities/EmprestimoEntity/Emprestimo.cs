using Lf.Biblioteca.Domain.Entities.AlunoEntity;
using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoEntity
{
    public partial class Emprestimo : BaseEntity
    {
        public int AlunoId { get; private set; }
        public DateTime DataEmprestimo { get; private set; }

        [JsonIgnore]
        public virtual Aluno Aluno { get; set; }

        [JsonIgnore]
        public virtual ICollection<EmprestimoExemplar> EmprestimoExemplar { get; set; }


		private Emprestimo(
            int id,
            int alunoId,
            DateTime dataEmprestimo
        )
        {
            Id = id;
            AlunoId = alunoId;
            DataEmprestimo = dataEmprestimo;

            EmprestimoExemplar = new HashSet<EmprestimoExemplar>();
		}

        public Emprestimo()
        {
			EmprestimoExemplar = new HashSet<EmprestimoExemplar>();
		}

        public static Result<Emprestimo> Create(
            int alunoId,
            DateTime dataEmprestimo,
            int id = 0
        )
        {
            var model = new Emprestimo(
                id,
                alunoId,
                dataEmprestimo
            );

            return model.Validate<Emprestimo>(new Validator());
        }
    }
}
