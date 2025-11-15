using Lf.Biblioteca.Domain.Entities.CategoriaEntity;
using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.LivroEntity
{
    public partial class Livro : BaseEntity
    {
        public string Titulo { get; private set; }
        public string? ISBN { get; private set; }
        public string Editora { get; private set; }
        public int AnoPublicacao { get; private set; }
        public int CategoriaId { get; private set; }

        [JsonIgnore]
        public virtual Categoria Categoria { get; set; }

        [JsonIgnore]
        public virtual ICollection<LivroAutor> LivroAutor { get; set; }

        [JsonIgnore]
        public virtual ICollection<Exemplar> Exemplar { get; set; }

        private Livro(
            int id,
            string titulo,
            string? iSBN,
            string editora,
            int anoPublicacao,
            int categoriaId
        )
        {
            Id = id;
            Titulo = titulo;
            ISBN = iSBN;
            Editora = editora;
            AnoPublicacao = anoPublicacao;
            CategoriaId = categoriaId;

            LivroAutor = new HashSet<LivroAutor>();
			Exemplar = new HashSet<Exemplar>();
		}

        public Livro()
        {
			LivroAutor = new HashSet<LivroAutor>();
			Exemplar = new HashSet<Exemplar>();
		}

        public static Result<Livro> Create(
            string titulo,
            string? iSBN,
            string editora,
            int anoPublicacao,
            int categoriaId,
            int id = 0
        )
        {
            var model = new Livro(
                id,
                titulo,
                iSBN,
                editora,
                anoPublicacao,
                categoriaId
            );

            return model.Validate<Livro>(new Validator());
        }
    }
}
