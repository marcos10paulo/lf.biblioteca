using Lf.Biblioteca.Domain.Entities.EmprestimoEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.EmprestimoExemplarEntity
{
    public partial class EmprestimoExemplar : BaseEntity
    {
        public int EmprestimoId { get; private set; }
        public int ExemplarId { get; private set; }
		public DateTime DataPrevistaDevolucao { get; set; }
		public DateTime? DataDevolucaoReal { get; set; }

		[JsonIgnore]
		public virtual Emprestimo Emprestimo { get; set; }


		[JsonIgnore]
        public virtual Exemplar Exemplar { get; set; }

        [JsonIgnore]
        public virtual ICollection<Renovacao> Renovacao { get; set; }

		private EmprestimoExemplar(
            int id,
            int emprestimoId,
            int exemplarId,
			DateTime dataPrevistaDevolucao,
			DateTime? dataDevolucaoReal
		)
        {
            Id = id;
            EmprestimoId = emprestimoId;
			ExemplarId = exemplarId;
			DataPrevistaDevolucao = dataPrevistaDevolucao;
			DataDevolucaoReal = dataDevolucaoReal;

			Renovacao = new HashSet<Renovacao>();

		}

        public EmprestimoExemplar()
        {
			Renovacao = new HashSet<Renovacao>();
		}

        public static Result<EmprestimoExemplar> Create(
            int emprestimoId,
            int exemplarId,
			DateTime dataPrevistaDevolucao,
			DateTime? dataDevolucaoReal,
			int id = 0
        )
        {
            var model = new EmprestimoExemplar(
                id,
                emprestimoId,
				exemplarId,
				dataPrevistaDevolucao,
				dataDevolucaoReal
			);

            return model.Validate(new Validator());
        }

        public void SetDataPrevistaDevolucao(DateTime dataPrevistaDevolucao)
        {
            this.DataPrevistaDevolucao = DataPrevistaDevolucao;
        }

        public void SetDataDevolucao(DateTime dataDevolucao)
        {
            this.DataDevolucaoReal = dataDevolucao;
        }
    }
}
