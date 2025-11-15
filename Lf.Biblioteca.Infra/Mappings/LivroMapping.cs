using Lf.Biblioteca.Domain.Entities.LivroEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class LivroMapping : IEntityTypeConfiguration<Livro>
    {
        public void Configure(EntityTypeBuilder<Livro> builder)
        {
            builder.ToTable("Livro");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.Titulo).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ISBN).HasMaxLength(13);
            builder.Property(o => o.Editora).IsRequired().HasMaxLength(50);
            builder.Property(o => o.AnoPublicacao).IsRequired();
            builder.Property(o => o.CategoriaId).IsRequired();

            builder.HasOne(o => o.Categoria).WithMany(o => o.Livros).HasForeignKey(o => o.CategoriaId);

        }
    }
}
