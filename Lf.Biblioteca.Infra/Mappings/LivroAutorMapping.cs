using Lf.Biblioteca.Domain.Entities.LivroAutorEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class LivroAutorMapping : IEntityTypeConfiguration<LivroAutor>
    {
        public void Configure(EntityTypeBuilder<LivroAutor> builder)
        {
            builder.ToTable("LivroAutor");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.LivroId).IsRequired();
            builder.Property(o => o.AutorId).IsRequired();

            builder.HasOne(o => o.Livro).WithMany(o => o.LivroAutor).HasForeignKey(o => o.LivroId);
			builder.HasOne(o => o.Autor).WithMany(o => o.LivroAutor).HasForeignKey(o => o.AutorId);

		}
    }
}
