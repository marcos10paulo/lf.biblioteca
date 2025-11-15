using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.CategoriaEntity
{
    public partial class Categoria : BaseEntity
    {
        public string Descricao { get; private set; }
        		
		public bool Ativo { get; private set; }

        [JsonIgnore]
        public virtual ICollection<Livro> Livros { get; set; }


        private Categoria(
            int id,
            string descricao,
            bool ativo
        )
        {
            Id = id;
            Descricao = descricao;
            Ativo = ativo;

			Livros = new HashSet<Livro>();

		}

        public Categoria()
        {
			Livros = new HashSet<Livro>();
		}

        public static Result<Categoria> Create(
            string descricao,
            bool ativo,
            int id = 0
        )
        {
            var model = new Categoria(
                id,
                descricao,
                ativo
            );

            return model.Validate<Categoria>(new Validator());
        }
    }
}
