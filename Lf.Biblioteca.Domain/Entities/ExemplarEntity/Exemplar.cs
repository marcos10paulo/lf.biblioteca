using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.ExemplarEntity
{
    public partial class Exemplar : BaseEntity
    {
        public int LivroId { get; private set; }
        public string CodigoPatrimonio { get; private set; }
        public int LocalizacaoId { get; private set; }
        public bool Disponivel { get; private set; }

        [JsonIgnore]
        public virtual Livro Livro { get; set; }

        [JsonIgnore]
        public virtual Localizacao Localizacao { get; set; }

        [JsonIgnore]
        public virtual ICollection<EmprestimoExemplar>  EmprestimoExemplar { get; set; }


		private Exemplar(
            int id,
            int livroId,
            string codigoPatrimonio,
            int localizacaoId,
            bool disponivel
        )
        {
            Id = id;
            LivroId = livroId;
            CodigoPatrimonio = codigoPatrimonio;
            LocalizacaoId = localizacaoId;
            Disponivel = disponivel;

            EmprestimoExemplar = new HashSet<EmprestimoExemplar>();

		}

        public Exemplar()
        {
			EmprestimoExemplar = new HashSet<EmprestimoExemplar>();
		}

        public static Result<Exemplar> Create(
            int livroId,
            string codigoPatrimonio,
            int localizacaoId,
            bool disponivel,
            int id = 0
        )
        {
            var model = new Exemplar(
                id,
                livroId,
                codigoPatrimonio,
				localizacaoId,
                disponivel
            );

            return model.Validate<Exemplar>(new Validator());
        }
    }
}
