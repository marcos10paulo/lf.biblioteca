using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.LocalizacaoEntity
{
    public partial class Localizacao : BaseEntity
    {
        public string Descricao { get; private set; }
        public string Bloco { get; private set; }
        public string? Sala { get; private set; }
        public string? Observacao { get; private set; }

        [JsonIgnore]
		public virtual ICollection<Exemplar> Exemplar { get; set; }

		private Localizacao(
            int id,
            string descricao,
            string bloco,
            string? sala,
            string? observacao
        )
        {
            Id = id;
            Descricao = descricao;
            Bloco = bloco;
            Sala = sala;
            Observacao = observacao;

            Exemplar = new HashSet<Exemplar>();
		}

        public Localizacao()
        {
			Exemplar = new HashSet<Exemplar>();
		}

        public static Result<Localizacao> Create(
            string descricao,
            string bloco,
            string? sala,
            string? observacao,
            int id = 0
        )
        {
            var model = new Localizacao(
                id,
                descricao,
                bloco,
                sala,
                observacao
            );

            return model.Validate<Localizacao>(new Validator());
        }
    }
}
