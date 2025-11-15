using Lf.Biblioteca.Domain.Entities.ExemplarEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class ExemplarMapping : IEntityTypeConfiguration<Exemplar>
    {
        public void Configure(EntityTypeBuilder<Exemplar> builder)
        {
            builder.ToTable("Exemplar");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.LivroId).IsRequired();
            builder.Property(o => o.CodigoPatrimonio).IsRequired().HasMaxLength(50);
            builder.Property(o => o.LocalizacaoId).IsRequired();
            builder.Property(o => o.Disponivel).IsRequired();

			builder.HasOne(o => o.Livro).WithMany(o => o.Exemplar).HasForeignKey(o => o.LivroId);
			builder.HasOne(o => o.Localizacao).WithMany(o => o.Exemplar).HasForeignKey(o => o.LocalizacaoId);
        }
    }
}
