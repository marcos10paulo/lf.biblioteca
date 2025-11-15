using Lf.Biblioteca.Domain.Entities.AutorEntity;
using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Lf.Library.Domain;
using Lf.Library.ResultPattern;
using System.Text.Json.Serialization;

namespace Lf.Biblioteca.Domain.Entities.LivroAutorEntity
{
    public partial class LivroAutor : BaseEntity
    {
        public int LivroId { get; private set; }
        public int AutorId { get; private set; }

        [JsonIgnore]
        public virtual Livro Livro { get; set; }

		[JsonIgnore]
		public virtual Autor Autor { get; set; }


		private LivroAutor(
            int id,
            int livroId,
            int autorId
        )
        {
            Id = id;
            LivroId = livroId;
            AutorId = autorId;
        }

        public LivroAutor()
        {
        }

        public static Result<LivroAutor> Create(
            int livroId,
            int autorId,
            int id = 0
        )
        {
            var model = new LivroAutor(
                id,
                livroId,
                autorId
            );

            return model.Validate<LivroAutor>(new Validator());
        }
    }
}
