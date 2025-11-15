using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.AlunoEntity
{
    public partial class Aluno : BaseEntity
    {
        public string Nome { get; private set; }
        public string Matricula { get; private set; }
        public string Email { get; private set; }
        public string Telefone { get; private set; }
        public string Curso { get; private set; }
        public DateTime? DataNascimento { get; private set; }

        [JsonIgnore]
		public virtual ICollection<Emprestimo> Emprestimo { get; set; }

		private Aluno(
            int id,
            string nome,
            string matricula,
            string email,
            string telefone,
            string curso,
            DateTime? dataNascimento
        )
        {
            Id = id;
            Nome = nome;
            Matricula = matricula;
            Email = email;
            Telefone = telefone;
            Curso = curso;
            DataNascimento = dataNascimento;

            Emprestimo = new HashSet<Emprestimo>();

		}

        public Aluno()
        {
			Emprestimo = new HashSet<Emprestimo>();
		}

        public static Result<Aluno> Create(
            string nome,
            string matricula,
            string email,
            string telefone,
            string curso,
			DateTime? dataNascimento,
			int id = 0
        )
        {
            var model = new Aluno(
                id,
                nome,
                matricula,
                email,
                telefone,
                curso,
                dataNascimento
            );

            return model.Validate<Aluno>(new Validator());
        }
    }
}
