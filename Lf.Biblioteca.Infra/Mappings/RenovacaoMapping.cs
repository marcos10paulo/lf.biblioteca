using Lf.Biblioteca.Domain.Entities.RenovacaoEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Lf.Biblioteca.Infra.Mappings
{
    public class RenovacaoMapping : IEntityTypeConfiguration<Renovacao>
    {
        public void Configure(EntityTypeBuilder<Renovacao> builder)
        {
            builder.ToTable("Renovacao");

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.HasKey(c => c.Id);

            builder.Property(o => o.EmprestimoExemplarId).IsRequired();
            builder.Property(o => o.DataRenovacao).IsRequired();
            builder.Property(o => o.NovaDataPrevistaDevolucao).IsRequired();

            builder.HasOne(o => o.EmprestimoExemplar).WithMany(o => o.Renovacao).HasForeignKey(o => o.EmprestimoExemplarId);
        }
    }
}
