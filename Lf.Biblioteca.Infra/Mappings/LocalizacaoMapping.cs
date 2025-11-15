using Lf.Biblioteca.Domain.Entities.LocalizacaoEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class LocalizacaoMapping : IEntityTypeConfiguration<Localizacao>
    {
        public void Configure(EntityTypeBuilder<Localizacao> builder)
        {
            builder.ToTable("Localizacao");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.Descricao).IsRequired().HasMaxLength(200);
            builder.Property(o => o.Bloco).IsRequired().HasMaxLength(20);
            builder.Property(o => o.Sala).HasMaxLength(20);
            builder.Property(o => o.Observacao);

        }
    }
}
