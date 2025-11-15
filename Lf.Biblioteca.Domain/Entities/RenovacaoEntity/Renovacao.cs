using Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.RenovacaoEntity
{
    public partial class Renovacao : BaseEntity
    {
        public int EmprestimoExemplarId { get; private set; }
        public DateTime DataRenovacao { get; private set; }
        public DateTime NovaDataPrevistaDevolucao { get; private set; }

        [JsonIgnore]
        public virtual EmprestimoExemplar EmprestimoExemplar { get; set; }


        private Renovacao(
            int id,
            int emprestimoExemplarId,
            DateTime dataRenovacao,
            DateTime novaDataPrevistaDevolucao
        )
        {
            Id = id;
			EmprestimoExemplarId = emprestimoExemplarId;
            DataRenovacao = dataRenovacao;
            NovaDataPrevistaDevolucao = novaDataPrevistaDevolucao;
        }

        public Renovacao()
        {
        }

        public static Result<Renovacao> Create(
            int emprestimoExemplarId,
            DateTime dataRenovacao,
            DateTime novaDataPrevistaDevolucao,
            int id = 0
        )
        {
            var model = new Renovacao(
                id,
				emprestimoExemplarId,
                dataRenovacao,
                novaDataPrevistaDevolucao
            );

            return model.Validate<Renovacao>(new Validator());
        }
    }
}
