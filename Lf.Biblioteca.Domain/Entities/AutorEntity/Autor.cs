using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.AutorEntity
{
    public partial class Autor : BaseEntity
    {
        public string Nome { get; private set; }

        [JsonIgnore]
        public virtual ICollection<LivroAutor> LivroAutor { get; set; }

        private Autor(
            int id,
            string nome
        )
        {
            Id = id;
            Nome = nome;

			LivroAutor = new HashSet<LivroAutor>();
		}

        public Autor()
        {
			LivroAutor = new HashSet<LivroAutor>();
		}

        public static Result<Autor> Create(
            string nome,
            int id = 0
        )
        {
            var model = new Autor(
                id,
                nome
            );

            return model.Validate<Autor>(new Validator());
        }
    }
}
